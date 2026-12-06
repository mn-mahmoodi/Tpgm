using Core.Entities;
using Core.Entities.Maintenance;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityAssignmentDto : BaseDto
    {
        public int MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }

        public int? CatalogCategoryId { get; set; }
        public string? CatalogCategoryName { get; set; }

        public int? CatalogId { get; set; }
        public string? CatalogTitle { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public bool IsOverridden { get; set; }

        public MaintenanceTriggerType TriggerType { get; set; }
        public string? TriggerTypeName { get; set; }

        public int? IntervalValue { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
    }

    public class MaintenanceActivityAssignmentCreateDto
    {
        public int MaintenanceActivityId { get; set; }

        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        public MaintenanceTriggerType TriggerType { get; set; }
        public int? IntervalValue { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }

        public int SortOrder { get; set; } = 0;
        public string? Remarks { get; set; }
    }


}
