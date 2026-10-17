using Core.Entities;

namespace Core.Interfaces
{
    /// <summary>
    /// مخزن تخصصی SystemEnum؛ علاوه بر عملیات پایه، درج با شناسه دستی (IDENTITY_INSERT)
    /// و بررسی ارجاع‌های موجود در سایر جداول را پشتیبانی می‌کند
    /// </summary>
    public interface ISystemEnumRepository : IRepository<SystemEnumEntity, int>
    {
        /// <summary>
        /// درج موجودیت با شناسه دستی با استفاده از SET IDENTITY_INSERT (در یک تراکنش واحد)
        /// در صورت وجود رکورد با همان Id، خطا برمی‌گرداند
        /// </summary>
        Task<SystemEnumEntity> AddWithManualIdAsync(SystemEnumEntity entity);

        /// <summary>
        /// بررسی اینکه آیا رکورد دیگری به این Enum ارجاع داده است (ستون‌های FK در سایر جداول)
        /// </summary>
        Task<bool> IsReferencedAsync(int id);

        /// <summary>
        /// تعداد فرزندان مستقیم یک Enum
        /// </summary>
        Task<int> CountChildrenAsync(int id);
    }
}