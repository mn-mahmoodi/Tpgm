using Core.Entities.Maintenance;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// انتساب یک فعالیت نگهداری به یک مالک مشخص.
    /// فقط یکی از سه FK باید مقدار بگیرد (CheckConstraint).
    /// </summary>
    public class MaintenanceActivityAssignmentEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        // ===== ویژگی‌های خاص این انتساب =====
        public bool IsOverridden { get; set; }

        /// <summary>SystemEnumTypes.MaintenanceTriggerType.</summary>
        public MaintenanceTriggerType TriggerType { get; set; }

        public int? IntervalValue { get; set; }

        /// <summary>SystemEnumTypes.IntervalUnit (Day/Month/Year/Hour/Cycle).</summary>
        public int? IntervalUnitId { get; set; }

        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }

        [MaxLength(500)]
        public string? ConditionCriteria { get; set; }

        public int? EventTypeId { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual MaintenanceEventTypeEntity? EventType { get; set; }

        [ForeignKey(nameof(MaintenanceActivityId))]
        public virtual MaintenanceActivityEntity MaintenanceActivity { get; set; } = null!;

        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }

        [ForeignKey(nameof(CatalogId))]
        public virtual CatalogEntity? Catalog { get; set; }

        [ForeignKey(nameof(AssetId))]
        public virtual AssetEntity? Asset { get; set; }
    }
}