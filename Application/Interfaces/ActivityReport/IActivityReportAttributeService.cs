using Application.DTOs.ActivityReport;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.ActivityReport
{
    /// <summary>
    /// سرویس مدیریت ویژگی‌های گزارش فعالیت
    /// </summary>
    public interface IActivityReportAttributeService : IService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeListDto, int>
    {
        /// <summary>
        /// دریافت ویژگی‌های مرتبط با یک دارایی
        /// </summary>
        Task<IEnumerable<ActivityReportAttributeDto>> GetByAssetIdAsync(int assetId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت ویژگی‌های مرتبط با یک فعالیت نگهداری
        /// </summary>
        Task<IEnumerable<ActivityReportAttributeDto>> GetByMaintenanceActivityIdAsync(int activityId, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت ویژگی‌های فعال برای یک نوع گزارش
        /// </summary>
        Task<IEnumerable<ActivityReportAttributeDto>> GetActiveAttributesAsync(int reportTypeId, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی اینکه آیا یک کلید ویژگی تکراری است
        /// </summary>
        Task<bool> IsAttributeKeyUniqueAsync(string attributeKey, int? excludeId = null, CancellationToken cancellationToken = default);
    }
}
