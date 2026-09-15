using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Maintenance
{
    public enum ActivityOwnerType
    {
        Category = 1,
        Catalog = 2,
        Asset = 3
    }

    public interface IMaintenanceActivitySyncService
    {
        Task SyncCategoryToCatalogAsync(int catalogId);
        Task SyncCatalogToAssetAsync(int assetId);
        Task PropagateCategoryActivityToCatalogsAsync(int categoryActivityId);
        Task PropagateCatalogActivityToAssetsAsync(int catalogActivityId);
        Task<List<MaintenanceActivityEntity>> GetActivitiesWithParentInfoAsync(ActivityOwnerType ownerType, int ownerId);
    }

    public class MaintenanceActivitySyncService : IMaintenanceActivitySyncService
    {
        private readonly IRepository<MaintenanceActivityEntity, int> _activityRepository;
        private readonly IRepository<CatalogEntity, int> _catalogRepository;
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly ILogger<MaintenanceActivitySyncService> _logger;

        public MaintenanceActivitySyncService(
            IRepository<MaintenanceActivityEntity, int> activityRepository,
            IRepository<CatalogEntity, int> catalogRepository,
            IRepository<AssetEntity, int> assetRepository,
            ILogger<MaintenanceActivitySyncService> logger)
        {
            _activityRepository = activityRepository;
            _catalogRepository = catalogRepository;
            _assetRepository = assetRepository;
            _logger = logger;
        }

        public async Task SyncCategoryToCatalogAsync(int catalogId)
        {
            var catalog = await _catalogRepository.Query()
                .FirstOrDefaultAsync(c => c.Id == catalogId);
            if (catalog == null) return;

            var categoryActivities = await _activityRepository.Query()
                .Where(a => a.CatalogCategoryId == catalog.CategoryId
                         && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            if (!categoryActivities.Any())
            {
                _logger.LogInformation("No category activities to sync for catalog {CatalogId}", catalogId);
                return;
            }

            foreach (var source in categoryActivities)
            {
                var existing = await _activityRepository.Query()
                    .AnyAsync(a => a.CatalogId == catalogId
                               && a.SourceActivityId == source.Id
                               && a.IsActive && !a.IsDeleted);
                if (existing) continue;

                var clone = CloneActivity(source, catalogId: catalogId);
                clone.SourceActivityId = source.Id;
                clone.IsInherited = true;
                clone.IsOverridden = false;
                await _activityRepository.AddAsync(clone);
            }

            await _activityRepository.SaveChangesAsync();
            _logger.LogInformation("Synced activities from category {CategoryId} to catalog {CatalogId}", catalog.CategoryId, catalogId);
        }

        public async Task SyncCatalogToAssetAsync(int assetId)
        {
            var asset = await _assetRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == assetId);
            if (asset == null || asset.CatalogId == 0) return;

            var catalogActivities = await _activityRepository.Query()
                .Where(a => a.CatalogId == asset.CatalogId
                         && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            if (!catalogActivities.Any())
            {
                _logger.LogInformation("No catalog activities to sync for asset {AssetId}", assetId);
                return;
            }

            foreach (var source in catalogActivities)
            {
                var existing = await _activityRepository.Query()
                    .AnyAsync(a => a.AssetId == assetId
                               && a.SourceActivityId == source.Id
                               && a.IsActive && !a.IsDeleted);
                if (existing) continue;

                var clone = CloneActivity(source, assetId: assetId);
                clone.SourceActivityId = source.Id;
                clone.IsInherited = true;
                clone.IsOverridden = false;
                await _activityRepository.AddAsync(clone);
            }

            await _activityRepository.SaveChangesAsync();
            _logger.LogInformation("Synced activities from catalog {CatalogId} to asset {AssetId}", asset.CatalogId, assetId);
        }

        public async Task PropagateCategoryActivityToCatalogsAsync(int categoryActivityId)
        {
            var source = await _activityRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == categoryActivityId);
            if (source == null || !source.CatalogCategoryId.HasValue) return;

            var catalogIds = await _catalogRepository.Query()
                .Where(c => c.CategoryId == source.CatalogCategoryId.Value)
                .Select(c => c.Id)
                .ToListAsync();

            var children = await _activityRepository.Query()
                .Where(a => a.SourceActivityId == source.Id
                         && a.CatalogId.HasValue
                         && catalogIds.Contains(a.CatalogId.Value)
                         && !a.IsOverridden
                         && a.IsActive && !a.IsDeleted)
                .ToListAsync();

            foreach (var child in children)
                UpdateChildFromSource(child, source);

            await _activityRepository.SaveChangesAsync();
            _logger.LogInformation("Propagated activity {SourceId} to {Count} catalogs", categoryActivityId, children.Count);
        }

        public async Task PropagateCatalogActivityToAssetsAsync(int catalogActivityId)
        {
            var source = await _activityRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == catalogActivityId);
            if (source == null || !source.CatalogId.HasValue) return;

            var children = await _activityRepository.Query()
                .Where(a => a.SourceActivityId == source.Id
                         && a.AssetId.HasValue
                         && !a.IsOverridden
                         && a.IsActive && !a.IsDeleted)
                .ToListAsync();

            foreach (var child in children)
                UpdateChildFromSource(child, source);

            await _activityRepository.SaveChangesAsync();
            _logger.LogInformation("Propagated activity {SourceId} to {Count} assets", catalogActivityId, children.Count);
        }

        public async Task<List<MaintenanceActivityEntity>> GetActivitiesWithParentInfoAsync(
            ActivityOwnerType ownerType, int ownerId)
        {
            var query = _activityRepository.Query()
                .Include(a => a.SourceActivity)
                .Include(a => a.ActivityType)
                .Include(a => a.TaskType)
                .Include(a => a.Criticality)
                .Include(a => a.TriggerType)
                .Include(a => a.RiskLevel)
                .AsQueryable();

            query = ownerType switch
            {
                ActivityOwnerType.Category => query.Where(a => a.CatalogCategoryId == ownerId && a.IsActive && !a.IsDeleted),
                ActivityOwnerType.Catalog => query.Where(a => a.CatalogId == ownerId && a.IsActive && !a.IsDeleted),
                ActivityOwnerType.Asset => query.Where(a => a.AssetId == ownerId && a.IsActive && !a.IsDeleted),
                _ => query.Where(a => false)
            };

            return await query.OrderBy(a => a.SortOrder).ToListAsync();
        }

        private MaintenanceActivityEntity CloneActivity(
            MaintenanceActivityEntity source,
            int? catalogCategoryId = null,
            int? catalogId = null,
            int? assetId = null)
        {
            return new MaintenanceActivityEntity
            {
                Name = source.Name,
                ActivityCode = source.ActivityCode,
                Description = source.Description,
                ActivityTypeId = source.ActivityTypeId,
                TaskTypeId = source.TaskTypeId,
                CriticalityId = source.CriticalityId,
                TriggerTypeId = source.TriggerTypeId,
                IntervalHours = source.IntervalHours,
                IntervalDays = source.IntervalDays,
                IntervalMonths = source.IntervalMonths,
                IntervalCycles = source.IntervalCycles,
                ConditionCriteria = source.ConditionCriteria,
                EstimatedDurationMinutes = source.EstimatedDurationMinutes,
                CrewSize = source.CrewSize,
                RequiredSkillLevelId = source.RequiredSkillLevelId,
                ExecutionLevelId = source.ExecutionLevelId,
                RequiresElectricalIsolation = source.RequiresElectricalIsolation,
                RequiresMechanicalIsolation = source.RequiresMechanicalIsolation,
                RequiresProcessIsolation = source.RequiresProcessIsolation,
                RequiresSimulation = source.RequiresSimulation,
                IsolationNotes = source.IsolationNotes,
                RequiresHotWorkPermit = source.RequiresHotWorkPermit,
                RequiresConfinedSpacePermit = source.RequiresConfinedSpacePermit,
                RequiresHeightPermit = source.RequiresHeightPermit,
                RequiresExcavationPermit = source.RequiresExcavationPermit,
                RequiresRadiographyPermit = source.RequiresRadiographyPermit,
                RequiresLiftingPermit = source.RequiresLiftingPermit,
                RequiresElectricalIsolationPermit = source.RequiresElectricalIsolationPermit,
                RequiresGasTesting = source.RequiresGasTesting,
                RequiresFireWatch = source.RequiresFireWatch,
                RequiresStandbyPerson = source.RequiresStandbyPerson,
                RequiresRescuePlan = source.RequiresRescuePlan,
                RequiresJSA = source.RequiresJSA,
                RiskLevelId = source.RiskLevelId,
                HSENotes = source.HSENotes,
                RequiredTools = source.RequiredTools,
                SpecialTools = source.SpecialTools,
                MeasuringInstruments = source.MeasuringInstruments,
                RequiredPPE = source.RequiredPPE,
                Consumables = source.Consumables,
                SpareParts = source.SpareParts,
                ReferenceDocument = source.ReferenceDocument,
                ProcedureSteps = source.ProcedureSteps,
                AcceptanceCriteria = source.AcceptanceCriteria,
                IsActive = source.IsActive,
                SortOrder = source.SortOrder,
                CatalogCategoryId = catalogCategoryId,
                CatalogId = catalogId,
                AssetId = assetId
            };
        }

        private void UpdateChildFromSource(MaintenanceActivityEntity child, MaintenanceActivityEntity source)
        {
            child.Name = source.Name;
            child.Description = source.Description;
            child.ActivityTypeId = source.ActivityTypeId;
            child.TaskTypeId = source.TaskTypeId;
            child.CriticalityId = source.CriticalityId;
            child.TriggerTypeId = source.TriggerTypeId;
            child.IntervalHours = source.IntervalHours;
            child.IntervalDays = source.IntervalDays;
            child.IntervalMonths = source.IntervalMonths;
            child.IntervalCycles = source.IntervalCycles;
            child.ConditionCriteria = source.ConditionCriteria;
            child.EstimatedDurationMinutes = source.EstimatedDurationMinutes;
            child.CrewSize = source.CrewSize;
            child.RequiredSkillLevelId = source.RequiredSkillLevelId;
            child.ExecutionLevelId = source.ExecutionLevelId;
            child.RequiresElectricalIsolation = source.RequiresElectricalIsolation;
            child.RequiresMechanicalIsolation = source.RequiresMechanicalIsolation;
            child.RequiresProcessIsolation = source.RequiresProcessIsolation;
            child.RequiresSimulation = source.RequiresSimulation;
            child.IsolationNotes = source.IsolationNotes;
            child.RequiresHotWorkPermit = source.RequiresHotWorkPermit;
            child.RequiresConfinedSpacePermit = source.RequiresConfinedSpacePermit;
            child.RequiresHeightPermit = source.RequiresHeightPermit;
            child.RequiresExcavationPermit = source.RequiresExcavationPermit;
            child.RequiresRadiographyPermit = source.RequiresRadiographyPermit;
            child.RequiresLiftingPermit = source.RequiresLiftingPermit;
            child.RequiresElectricalIsolationPermit = source.RequiresElectricalIsolationPermit;
            child.RequiresGasTesting = source.RequiresGasTesting;
            child.RequiresFireWatch = source.RequiresFireWatch;
            child.RequiresStandbyPerson = source.RequiresStandbyPerson;
            child.RequiresRescuePlan = source.RequiresRescuePlan;
            child.RequiresJSA = source.RequiresJSA;
            child.RiskLevelId = source.RiskLevelId;
            child.HSENotes = source.HSENotes;
            child.RequiredTools = source.RequiredTools;
            child.SpecialTools = source.SpecialTools;
            child.MeasuringInstruments = source.MeasuringInstruments;
            child.RequiredPPE = source.RequiredPPE;
            child.Consumables = source.Consumables;
            child.SpareParts = source.SpareParts;
            child.ReferenceDocument = source.ReferenceDocument;
            child.ProcedureSteps = source.ProcedureSteps;
            child.AcceptanceCriteria = source.AcceptanceCriteria;
            child.SortOrder = source.SortOrder;
        }
    }
}
