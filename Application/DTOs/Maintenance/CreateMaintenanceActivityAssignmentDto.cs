using Core.Entities.Maintenance;

namespace Application.DTOs.Maintenance
{
    public class CreateMaintenanceActivityAssignmentDto
    {
        public int? MaintenanceScheduleId { get; set; }
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }
        public bool? IsOverridden { get; set; }

        // NOTE: این فیلدها در Entity همچنان int هستند (FK به SystemEnum) — تغییر نکرده‌اند
        public int TriggerTypeId { get; set; }
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }

        // FK به MaintenanceEventTypeEntity (نه enum)
        public int? EventTypeId { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }
    }
}
