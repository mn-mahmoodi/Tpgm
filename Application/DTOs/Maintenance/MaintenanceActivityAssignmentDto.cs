using Core.Entities.Maintenance;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityAssignmentDto
    {
        public int Id { get; set; }
        public int MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityName { get; set; } // ⭐ نام فعالیت
        public int? AssetId { get; set; }

        // تنظیمات زمان‌بندی
        public int TriggerTypeId { get; set; }
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }
        public int? EventTypeId { get; set; }
        public MaintenanceEventTypeDto? EventType { get; set; } // اگر نیاز دارید نام رویداد نمایش داده شود

        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class MaintenanceEventTypeDto : BaseDto<int>
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
