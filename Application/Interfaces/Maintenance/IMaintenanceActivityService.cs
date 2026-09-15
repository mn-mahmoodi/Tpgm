using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Maintenance
{
    public interface IMaintenanceActivityService : IService<MaintenanceActivityEntity, MaintenanceActivityDto, MaintenanceActivityDto, int>
    {
        Task<IEnumerable<MaintenanceActivityDto>> GetByScheduleAsync(int scheduleId);
        Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogCategoryAsync(int categoryId);
        Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogAsync(int catalogId);
        Task<IEnumerable<MaintenanceActivityDto>> GetByAssetAsync(int assetId);
        Task BulkCreateAsync(int ownerId, string ownerType, List<MaintenanceActivityDto> activities);
        Task BulkDeleteByCatalogAsync(int catalogId, List<int> keepIds);
    }
}
