using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Maintenance
{
    /// <summary>
    /// سرویس خواندن فعالیت‌های نگهداری
    /// </summary>
    public interface IMaintenanceActivityQueryService : IReadService<MaintenanceActivityEntity, MaintenanceActivityListDto, MaintenanceActivityDto, int>
    {
        /// <summary>
        /// دریافت فعالیت‌های نگهداری بر اساس دارایی
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> GetByAssetAsync(int assetId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت فعالیت‌های نگهداری بر اساس نوع
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> GetByTypeAsync(short activityTypeCode, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت فعالیت‌های نگهداری فعال
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> GetActiveActivitiesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت فعالیت‌های نگهداری پیشگیرانه
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> GetPreventiveActivitiesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت فعالیت‌های نگهداری اصلاحی
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> GetCorrectiveActivitiesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// جستجو در فعالیت‌های نگهداری
        /// </summary>
        Task<IEnumerable<MaintenanceActivityDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// سرویس نوشتن فعالیت‌های نگهداری
    /// </summary>
    public interface IMaintenanceActivityCommandService
    {
        /// <summary>
        /// ایجاد فعالیت نگهداری جدید
        /// </summary>
        Task<MaintenanceActivityDto> CreateAsync(MaintenanceActivityCreateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// بروزرسانی فعالیت نگهداری
        /// </summary>
        Task<MaintenanceActivityDto> UpdateAsync(int id, MaintenanceActivityUpdateDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// حذف نرم فعالیت نگهداری
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// فعال کردن فعالیت نگهداری
        /// </summary>
        Task<MaintenanceActivityDto> ActivateAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// غیرفعال کردن فعالیت نگهداری
        /// </summary>
        Task<MaintenanceActivityDto> DeactivateAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// کپی کردن فعالیت نگهداری
        /// </summary>
        Task<MaintenanceActivityDto> DuplicateAsync(int id, string newTitle, CancellationToken cancellationToken = default);
    }
}
