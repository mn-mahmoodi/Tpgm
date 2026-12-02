using Core.Entities;
using Core.Entities.Maintenance;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityAssignmentDto
    {
        public int Id { get; set; }
        public int MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityName { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public int? CatalogCategoryId { get; set; }

        // NOTE: در Entity هنوز int است (FK SystemEnum)
        public MaintenanceTriggerType TriggerType { get; set; }
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }
        public int? EventTypeId { get; set; }
        public MaintenanceEventTypeDto? EventType { get; set; }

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
