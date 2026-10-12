using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// انتساب یک فعالیت نگهداری به یک مالک مشخص (برنامه سرویس، کاتالوگ‌کاتگوری، کاتالوگ یا دارایی).
    /// یک فعالیت می‌تواند به چند مالک انتساب یابد بدون تکرار تعریف فعالیت.
    /// فقط یکی از چهار FK مقدار می‌گیرد (Polymorphic Owner - Approach B).
    /// </summary>
    public class MaintenanceActivityAssignmentEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
        public int? MaintenanceScheduleId { get; set; }
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        // ===== ویژگی‌های خاص این انتساب =====
        public bool IsOverridden { get; set; }
        public int? IntervalHoursOverride { get; set; }
        public int? IntervalDaysOverride { get; set; }
        public int? IntervalMonthsOverride { get; set; }
        public int? IntervalCyclesOverride { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual MaintenanceActivityEntity MaintenanceActivity { get; set; } = null!;
        public virtual MaintenanceScheduleEntity? MaintenanceSchedule { get; set; }
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
    }
}
