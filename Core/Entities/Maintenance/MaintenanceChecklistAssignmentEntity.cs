using Core.Entities.ActivityReport;

namespace Core.Entities
{
    /// <summary>
    /// انتساب یک آیتم چک‌لیست به یک مالک.
    /// فقط یکی از چهار FK مالکیت مقدار می‌گیرد (CheckConstraint).
    /// ActivityReportAttributeId اختیاری است و «محل نمایش» را تعیین می‌کند (نه مالکیت).
    /// </summary>
    public class MaintenanceChecklistAssignmentEntity : BaseEntity
    {
        public int MaintenanceChecklistId { get; set; }

        // ===== مالکیت (فقط یکی) =====
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }
        public int? MaintenanceActivityId { get; set; }

        // ===== محل نمایش در گزارش (اختیاری — نه مالکیت) =====
        public int? ActivityReportAttributeId { get; set; }

        // ===== وراثت =====
        public int? InheritedFromAssignmentId { get; set; }
        public bool IsCustomized { get; set; }

        // ===== چیدمان =====
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        // ===== روابط =====
        public virtual MaintenanceChecklistEntity MaintenanceChecklist { get; set; } = null!;
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual ActivityReportAttributeEntity? ActivityReportAttribute { get; set; }
        public virtual MaintenanceChecklistAssignmentEntity? InheritedFromAssignment { get; set; }
    }
}