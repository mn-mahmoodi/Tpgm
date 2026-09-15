using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Maintenance
{
    [Route("api/maintenance-activities")]
    public class MaintenanceActivitiesController
        : BaseController<MaintenanceActivityEntity, MaintenanceActivityDto, MaintenanceActivityDto, int>
    {
        private readonly IMaintenanceActivityService _activityService;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IRepository<MaintenanceActivityEntity, int> _activityRepository;

        public MaintenanceActivitiesController(
            IMaintenanceActivityService activityService,
            IMaintenanceActivitySyncService syncService,
            IRepository<MaintenanceActivityEntity, int> activityRepository,
            ILogger<MaintenanceActivitiesController> logger)
            : base(activityService, logger)
        {
            _activityService = activityService;
            _syncService = syncService;
            _activityRepository = activityRepository;
        }

        [HttpGet("by-schedule/{scheduleId}")]
        public async Task<ActionResult<ApiListResult<MaintenanceActivityDto>>> GetBySchedule(int scheduleId)
        {
            var items = await _activityService.GetByScheduleAsync(scheduleId);
            var list = items.ToList();
            return Ok(new ApiListResult<MaintenanceActivityDto>(list, 1, list.Count, list.Count));
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<ApiListResult<MaintenanceActivityDto>>> GetByCatalogCategory(int categoryId)
        {
            var items = await _activityService.GetByCatalogCategoryAsync(categoryId);
            var list = items.ToList();
            return Ok(new ApiListResult<MaintenanceActivityDto>(list, 1, list.Count, list.Count));
        }

        [HttpGet("by-catalog/{catalogId}")]
        public async Task<ActionResult<ApiListResult<MaintenanceActivityDto>>> GetByCatalog(int catalogId)
        {
            var items = await _activityService.GetByCatalogAsync(catalogId);
            var list = items.ToList();
            return Ok(new ApiListResult<MaintenanceActivityDto>(list, 1, list.Count, list.Count));
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<ActionResult<ApiListResult<MaintenanceActivityDto>>> GetByAsset(int assetId)
        {
            var items = await _activityService.GetByAssetAsync(assetId);
            var list = items.ToList();
            return Ok(new ApiListResult<MaintenanceActivityDto>(list, 1, list.Count, list.Count));
        }

        [HttpPost("bulk/{ownerType}/{ownerId}")]
        public async Task<IActionResult> BulkCreate(string ownerType, int ownerId, [FromBody] List<MaintenanceActivityDto> activities)
        {
            await _activityService.BulkCreateAsync(ownerId, ownerType, activities);
            return Ok(new { message = "Activities created successfully" });
        }

        [HttpDelete("bulk/by-catalog/{catalogId}")]
        public async Task<IActionResult> BulkDeleteByCatalog(int catalogId, [FromQuery] string keepIds)
        {
            var ids = string.IsNullOrEmpty(keepIds)
                ? new List<int>()
                : keepIds.Split(',').Select(int.Parse).ToList();

            await _activityService.BulkDeleteByCatalogAsync(catalogId, ids);
            return NoContent();
        }

        // ===== Sync endpoints =====

        [HttpPost("sync/category-to-catalog/{catalogId}")]
        public async Task<IActionResult> SyncCategoryToCatalog(int catalogId)
        {
            await _syncService.SyncCategoryToCatalogAsync(catalogId);
            return Ok(new { message = "Sync completed" });
        }

        [HttpPost("sync/catalog-to-asset/{assetId}")]
        public async Task<IActionResult> SyncCatalogToAsset(int assetId)
        {
            await _syncService.SyncCatalogToAssetAsync(assetId);
            return Ok(new { message = "Sync completed" });
        }

        [HttpPost("sync/propagate-category/{sourceActivityId}")]
        public async Task<IActionResult> PropagateCategoryActivity(int sourceActivityId)
        {
            await _syncService.PropagateCategoryActivityToCatalogsAsync(sourceActivityId);
            return Ok(new { message = "Propagation completed" });
        }

        [HttpPost("sync/propagate-catalog/{sourceActivityId}")]
        public async Task<IActionResult> PropagateCatalogActivity(int sourceActivityId)
        {
            await _syncService.PropagateCatalogActivityToAssetsAsync(sourceActivityId);
            return Ok(new { message = "Propagation completed" });
        }

        // ===== Override endpoint =====

        [HttpPatch("{activityId}/override")]
        public async Task<IActionResult> ToggleOverride(int activityId, [FromBody] ToggleOverrideDto dto)
        {
            var activity = await _activityRepository.Query()
                .FirstOrDefaultAsync(a => a.Id == activityId);
            if (activity == null) return NotFound();

            activity.IsOverridden = dto.IsOverridden;
            await _activityRepository.SaveChangesAsync();
            return Ok(new { message = "Override status updated" });
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] MaintenanceActivityDto dto)
        {
            var result = await base.Update(id, dto);

            if (result is ObjectResult objectResult && objectResult.Value is MaintenanceActivityDto updatedDto)
            {
                var updatedActivity = await _activityRepository.Query()
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (updatedActivity != null)
                {
                    if (updatedActivity.CatalogCategoryId.HasValue)
                    {
                        await _syncService.PropagateCategoryActivityToCatalogsAsync(id);
                    }
                    else if (updatedActivity.CatalogId.HasValue)
                    {
                        await _syncService.PropagateCatalogActivityToAssetsAsync(id);
                    }
                }
            }

            return result;
        }
    }

    public class ToggleOverrideDto
    {
        public bool IsOverridden { get; set; }
    }
}
