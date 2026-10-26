using Core.Entities.Maintenance;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityAssignmentDto
    {
        public int Id { get; set; }
        public int MaintenanceActivityId { get; set; }
        public int? MaintenanceScheduleId { get; set; }
        public string? MaintenanceScheduleName { get; set; }
        public int? CatalogCategoryId { get; set; }
        public string? CatalogCategoryName { get; set; }
        public int? CatalogId { get; set; }
        public string? CatalogName { get; set; }
        public int? AssetId { get; set; }
        public string? AssetName { get; set; }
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
        public virtual MaintenanceEventTypeEntity? EventType { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
    }
}
