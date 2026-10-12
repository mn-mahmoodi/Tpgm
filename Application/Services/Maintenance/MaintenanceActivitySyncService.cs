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
        private readonly IRepository<MaintenanceActivityAssignmentEntity, int> _assignmentRepository;
        private readonly IRepository<CatalogEntity, int> _catalogRepository;
        private readonly IRepository<AssetEntity, int> _assetRepository;
        private readonly ILogger<MaintenanceActivitySyncService> _logger;

        public MaintenanceActivitySyncService(
            IRepository<MaintenanceActivityEntity, int> activityRepository,
            IRepository<MaintenanceActivityAssignmentEntity, int> assignmentRepository,
            IRepository<CatalogEntity, int> catalogRepository,
            IRepository<AssetEntity, int> assetRepository,
            ILogger<MaintenanceActivitySyncService> logger)
        {
            _activityRepository = activityRepository;
            _assignmentRepository = assignmentRepository;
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
                .Include(a => a.Assignments)
                .Where(a => a.Assignments.Any(x => x.CatalogCategoryId == catalog.CategoryId && x.IsActive && !x.IsDeleted)
                         && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            if (!categoryActivities.Any())
            {
                _logger.LogInformation("No category activities to sync for catalog {CatalogId}", catalogId);
                return;
            }

            foreach (var activity in categoryActivities)
            {
                var alreadyAssigned = activity.Assignments
                    .Any(x => x.CatalogId == catalogId && !x.IsDeleted);
                if (alreadyAssigned) continue;

                activity.Assignments.Add(new MaintenanceActivityAssignmentEntity
                {
                    CatalogId = catalogId,
                    IsActive = true
                });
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
                .Include(a => a.Assignments)
                .Where(a => a.Assignments.Any(x => x.CatalogId == asset.CatalogId && x.IsActive && !x.IsDeleted)
                         && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();

            if (!catalogActivities.Any())
            {
                _logger.LogInformation("No catalog activities to sync for asset {AssetId}", assetId);
                return;
            }

            foreach (var activity in catalogActivities)
            {
                var alreadyAssigned = activity.Assignments
                    .Any(x => x.AssetId == assetId && !x.IsDeleted);
                if (alreadyAssigned) continue;

                activity.Assignments.Add(new MaintenanceActivityAssignmentEntity
                {
                    AssetId = assetId,
                    IsActive = true
                });
            }

            await _activityRepository.SaveChangesAsync();
            _logger.LogInformation("Synced activities from catalog {CatalogId} to asset {AssetId}", asset.CatalogId, assetId);
        }

        public async Task PropagateCategoryActivityToCatalogsAsync(int categoryActivityId)
        {
            // با مدل انتساب، فعالیت یکتاست و تغییرات به‌صورت خودکار در همه مالکان اعمال می‌شود.
            // این متد برای سازگاری حفظ شده و فقط لاگ می‌کند.
            _logger.LogInformation("Propagation for category activity {Id} is a no-op with assignment model", categoryActivityId);
            await Task.CompletedTask;
        }

        public async Task PropagateCatalogActivityToAssetsAsync(int catalogActivityId)
        {
            // با مدل انتساب، فعالیت یکتاست و تغییرات به‌صورت خودکار در همه مالکان اعمال می‌شود.
            _logger.LogInformation("Propagation for catalog activity {Id} is a no-op with assignment model", catalogActivityId);
            await Task.CompletedTask;
        }

        public async Task<List<MaintenanceActivityEntity>> GetActivitiesWithParentInfoAsync(
            ActivityOwnerType ownerType, int ownerId)
        {
            var query = _activityRepository.Query()
                .Include(a => a.Assignments)
                .Include(a => a.SourceActivity)
                .Include(a => a.ActivityType)
                .Include(a => a.TaskType)
                .Include(a => a.Criticality)
                .Include(a => a.TriggerType)
                .Include(a => a.RiskLevel)
                .Where(a => a.IsActive && !a.IsDeleted)
                .AsQueryable();

            query = ownerType switch
            {
                ActivityOwnerType.Category => query.Where(a => a.Assignments.Any(x => x.CatalogCategoryId == ownerId && x.IsActive && !x.IsDeleted)),
                ActivityOwnerType.Catalog => query.Where(a => a.Assignments.Any(x => x.CatalogId == ownerId && x.IsActive && !x.IsDeleted)),
                ActivityOwnerType.Asset => query.Where(a => a.Assignments.Any(x => x.AssetId == ownerId && x.IsActive && !x.IsDeleted)),
                _ => query.Where(a => false)
            };

            return await query.OrderBy(a => a.SortOrder).ToListAsync();
        }
    }
}
