using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Maintenance
{
    public class MaintenanceActivityService
        : BaseService<MaintenanceActivityEntity, MaintenanceActivityDto, MaintenanceActivityDto, int>,
          IMaintenanceActivityService
    {
        private readonly IRepository<MaintenanceActivityEntity, int> _activityRepository;

        public MaintenanceActivityService(
            IRepository<MaintenanceActivityEntity, int> repository,
            IMapper mapper,
            ILogger<MaintenanceActivityService> logger)
            : base(repository, mapper, logger)
        {
            _activityRepository = repository;
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByScheduleAsync(int scheduleId)
        {
            var entities = await _activityRepository.Query()
                .Include(a => a.ActivityType).Include(a => a.TaskType)
                .Include(a => a.TriggerType).Include(a => a.Criticality)
                .Include(a => a.RiskLevel)
                .Where(a => a.MaintenanceScheduleId == scheduleId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogCategoryAsync(int categoryId)
        {
            var entities = await _activityRepository.Query()
                .Include(a => a.ActivityType).Include(a => a.TaskType)
                .Include(a => a.TriggerType).Include(a => a.Criticality)
                .Include(a => a.RiskLevel)
                .Where(a => a.CatalogCategoryId == categoryId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogAsync(int catalogId)
        {
            var entities = await _activityRepository.Query()
                .Include(a => a.ActivityType).Include(a => a.TaskType)
                .Include(a => a.TriggerType).Include(a => a.Criticality)
                .Include(a => a.RiskLevel).Include(a => a.SourceActivity)
                .Where(a => a.CatalogId == catalogId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByAssetAsync(int assetId)
        {
            var entities = await _activityRepository.Query()
                .Include(a => a.ActivityType).Include(a => a.TaskType)
                .Include(a => a.TriggerType).Include(a => a.Criticality)
                .Include(a => a.RiskLevel).Include(a => a.SourceActivity)
                .Where(a => a.AssetId == assetId && a.IsActive && !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task BulkCreateAsync(int ownerId, string ownerType, List<MaintenanceActivityDto> activities)
        {
            var entities = new List<MaintenanceActivityEntity>();
            int sort = 0;

            foreach (var dto in activities)
            {
                var entity = _mapper.Map<MaintenanceActivityEntity>(dto);
                entity.SortOrder = sort++;

                switch (ownerType.ToLower())
                {
                    case "schedule":
                        entity.MaintenanceScheduleId = ownerId;
                        break;
                    case "catalogcategory":
                        entity.CatalogCategoryId = ownerId;
                        break;
                    case "catalog":
                        entity.CatalogId = ownerId;
                        break;
                    case "asset":
                        entity.AssetId = ownerId;
                        break;
                }

                entities.Add(entity);
            }

            await _activityRepository.AddRangeAsync(entities);
            await _activityRepository.SaveChangesAsync();
        }

        public async Task BulkDeleteByCatalogAsync(int catalogId, List<int> keepIds)
        {
            var existing = await _activityRepository.Query()
                .Where(a => a.CatalogId == catalogId && a.IsActive && !a.IsDeleted)
                .ToListAsync();

            foreach (var entity in existing)
            {
                if (!keepIds.Contains(entity.Id))
                {
                    _activityRepository.Remove(entity);
                }
            }

            await _activityRepository.SaveChangesAsync();
        }
    }
}
