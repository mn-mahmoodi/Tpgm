using Application.DTOs.Common;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Common
{
    /// <summary>
    /// سرویس مدیریت Enum‌های سیستمی (جدول SystemEnums)
    /// </summary>
    public interface ISystemEnumService : IService<SystemEnumEntity, SystemEnumDto, SystemEnumListDto, int>
    {
        /// <summary>
        /// دریافت تمام Enum‌های یک خانواده (Family)
        /// </summary>
        Task<IEnumerable<SystemEnumDto>> GetByFamilyAsync(string family, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت یک Enum بر اساس Family و Code
        /// </summary>
        Task<SystemEnumDto?> GetByFamilyAndCodeAsync(string family, short code, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت لیست تمام Family‌های موجود
        /// </summary>
        Task<IEnumerable<string>> GetAllFamiliesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// جستجو در Enum‌ها بر اساس عنوان
        /// </summary>
        Task<IEnumerable<SystemEnumDto>> SearchAsync(string searchTerm, string? family = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// بررسی وجود یک Code در یک Family
        /// </summary>
        Task<bool> CodeExistsAsync(string family, short code, int? excludeId = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// دریافت بزرگترین Code در یک Family
        /// </summary>
        Task<short> GetMaxCodeInFamilyAsync(string family, CancellationToken cancellationToken = default);
    }
}
