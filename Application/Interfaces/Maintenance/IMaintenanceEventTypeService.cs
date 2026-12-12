using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Maintenance
{
    /// <summary>
    /// سرویس مدیریت انواع رویداد نگهداری
    /// </summary>
    public interface IMaintenanceEventTypeService : IService<MaintenanceEventTypeEntity, MaintenanceEventTypeDto, MaintenanceEventTypeListDto, int>
    {
        /// <summary>
        /// دریافت انواع رویداد فعال
        /// </summary>
        Task<IEnumerable<MaintenanceEventTypeDto>> GetActiveEventTypesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت انواع رویداد بر اساس نوع نگهداری
        /// </summary>
        Task<IEnumerable<MaintenanceEventTypeDto>> GetByMaintenanceTypeAsync(short maintenanceTypeCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// جستجو در انواع رویداد
        /// </summary>
        Task<IEnumerable<MaintenanceEventTypeDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی وجود کد رویداد
        /// </summary>
        Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت نوع رویداد بر اساس کد
        /// </summary>
        Task<MaintenanceEventTypeDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    }
}
