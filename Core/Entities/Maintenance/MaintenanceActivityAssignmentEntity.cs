using Core.Entities.Maintenance;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class MaintenanceActivityAssignmentEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        // فقط یکی از این سه مورد باید مقدار داشته باشد
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        public bool IsOverridden { get; set; }

        public MaintenanceTriggerType TriggerType { get; set; }
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }
        public int? EventTypeId { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }

        public virtual MaintenanceActivityEntity MaintenanceActivity { get; set; } = null!;
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MaintenanceEventTypeEntity? EventType { get; set; }
    }
}