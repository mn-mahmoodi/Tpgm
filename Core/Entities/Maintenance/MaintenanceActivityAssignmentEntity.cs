using Core.Entities.Maintenance;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public bool? IsOverridden { get; set; }

        // ⭐ مکانیزم فعال‌سازی
        public int TriggerTypeId { get; set; }

        // ⭐ حالت زمانی (Time-based)
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }

        // ⭐ حالت ساعت کارکرد (Operating Hours)
        public decimal? IntervalOperatingHours { get; set; }

        // ⭐ حالت سیکل (Cycles)
        public int? IntervalCycles { get; set; }

        // ⭐ حالت شرطی (Condition)
        public string? ConditionCriteria { get; set; }

        // ⭐ حالت رویدادی (Event)
        public int? EventTypeId { get; set; }


        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual MaintenanceEventTypeEntity? EventType { get; set; }

        [ForeignKey(nameof(MaintenanceActivityId))]
        public virtual MaintenanceActivityEntity MaintenanceActivity { get; set; } = null!;
        public virtual MaintenanceScheduleEntity? MaintenanceSchedule { get; set; }
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }

        [ForeignKey(nameof(CatalogId))]
        public virtual CatalogEntity? Catalog { get; set; }

        [ForeignKey(nameof(AssetId))]
        public virtual AssetEntity? Asset { get; set; }
    }
}
