using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// کلاس پایه برای تمام موجودیت‌ها با کلید از نوع TKey
    /// </summary>
    public abstract class BaseEntity<TKey> : IAuditable, ISoftDelete
    {
        [Key]
        public TKey Id { get; set; } = default!;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        public int CreatedById { get; set; } = 0;

        public DateTime? ModifyDate { get; set; }

        public int? ModifiedById { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual UserEntity? CreatedBy { get; set; }

        public virtual UserEntity? ModifiedBy { get; set; }
    }

    /// <summary>
    /// کلاس پایه برای موجودیت‌ها با کلید از نوع int
    /// </summary>
    public abstract class BaseEntity : BaseEntity<int> { }

    /// <summary>
    /// اینترفیس موجودیت‌های قابل حسابرسی
    /// </summary>
    public interface IAuditable
    {
        DateTime CreateDate { get; set; }
        int CreatedById { get; set; }
        DateTime? ModifyDate { get; set; }
        int? ModifiedById { get; set; }
    }

    /// <summary>
    /// اینترفیس موجودیت‌های دارای حذف نرم
    /// </summary>
    public interface ISoftDelete
    {
        bool IsDeleted { get; set; }
    }


    /// <summary>
    /// ردیفی که «واحد مالک» دارد (اسناد تراکنشی مثل دستور کار/تیکت که دید مستقل ندارند و دیدشان از مالک می‌آید).
    /// </summary>
    public interface IOwnedByUnit
    {
        int OwnerOrgUnitId { get; set; }
        OrganizationUnitEntity OwnerOrgUnit { get; set; }
    }

    /// <summary>
    /// ردیف Master/مرجع که قابل اشتراک‌گذاری بین واحدهاست (کاتالوگ، دارایی، انبار، فعالیت نگهداری، چک‌لیست ...).
    /// تعریف/تغییر Visibility به Organization فقط با claim «{Resource}.ManageShared».
    /// </summary>
    public interface IShareable : IOwnedByUnit
    {
        VisibilityLevel Visibility { get; set; }
        DateTime? VisibilityChangedDate { get; set; }
        int? VisibilityChangedById { get; set; }
        UserEntity? VisibilityChangedBy { get; set; }
    }

    /// <summary>
    /// سطح دید یک ردیف (برای هر انتیتی Master که IShareable را پیاده کند).
    /// مقدار پیش‌فرض Organization است تا داده‌های موجود تغییر رفتار ندهند.
    /// </summary>
    public enum VisibilityLevel : short
    {
        /// <summary>سازمانی (Shared): برای همهٔ واحدها قابل مشاهده/استفاده است.</summary>
        Organization = 1821,
        /// <summary>اختصاصی واحد (OwnerOnly): فقط اعضای واحد مالک (و دارندگان Grant) می‌بینند. مالک الزامی است.</summary>
        Unit = 1822,
        /// <summary>
        /// محدود: فقط دارندگان Grant صریح (Asset / EntryType / AssetCategory / Warehouse ...) یا claim «ViewAll».
        /// عضویت در واحد مالک و Grantهای OrgUnit این ردیف را «باز نمی‌کنند». مالک (متصدی) الزامی است.
        /// </summary>
        Restricted = 1823
    }

}
