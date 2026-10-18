using Core.Entities.ActivityReport;

namespace Core.Entities
{
    /// <summary>
    /// انتساب یک آیتم چک‌لیست به یک مالک (دسته، کاتالوگ، دارایی، فعالیت یا فیلد پویای گزارش).
    /// رابطه چند-به-چند، مدیریت وراثت و اتصال به گزارش.
    /// </summary>
    public class MaintenanceChecklistAssignmentEntity : BaseEntity
    {
        public int MaintenanceChecklistId { get; set; }

        // ===== مالکیت (فقط یکی از این ۵ مورد مقدار می‌گیرد) =====
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }
        public int? MaintenanceActivityId { get; set; }

        // ⭐ اتصال به فیلد پویای گزارش (برای تعیین اینکه این چک‌لیست در کدام فیلد نمایش داده شود)
        public int? ActivityReportAttributeId { get; set; }

        // ===== اطلاعات وراثت =====
        /// <summary>
        /// اگر این آیتم از یک مالک بالاتر (مثلاً از دسته به کاتالوگ) ارث‌بری شده باشد،
        /// شناسه انتساب اصلی (والد) در این فیلد ذخیره می‌شود.
        /// </summary>
        public int? InheritedFromAssignmentId { get; set; }

        /// <summary>
        /// آیا این کپی توسط کاربر ویرایش (سفارشی‌سازی) شده است؟
        /// </summary>
        public bool IsCustomized { get; set; }

        // ===== تنظیمات چیدمان در فیلد گزارش (وقتی ActivityReportAttributeId پر است) =====
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        // ===== روابط =====
        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }

        // ⭐ رابطه با فیلد پویای گزارش
        public virtual ActivityReportAttributeEntity? ActivityReportAttribute { get; set; }
    }
}