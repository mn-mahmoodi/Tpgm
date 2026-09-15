
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    /// <summary>
    /// برنامه سرویس دوره‌ای برای دارایی‌ها
    /// </summary>
    public class MaintenanceScheduleEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int MaintenanceTypeId { get; set; }   // SystemEnumTypes.MaintenanceType
        public int? CatalogId { get; set; }
        public int? CategoryId { get; set; }

        // پارامترهای زمان‌بندی
        public int ScheduleTypeId { get; set; }      // SystemEnumTypes.ScheduleType
        public int? IntervalValue { get; set; }
        public string? IntervalUnit { get; set; }    // Day, Month, Year, Hour, Cycle
        public int? DayOfMonth { get; set; }
        public int? MonthOfYear { get; set; }
        public DateTime? FixedDate { get; set; }

        public bool IsActive { get; set; } = true;
        public int? LeadTimeDays { get; set; }

        // ===== وراثت =====
        public int? SourceScheduleId { get; set; }
        public bool IsInherited { get; set; }
        public bool IsOverridden { get; set; }

        public virtual SystemEnumEntity MaintenanceType { get; set; } = null!;
        public virtual SystemEnumEntity ScheduleType { get; set; } = null!;
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual CatalogCategoryEntity? Category { get; set; }

        public virtual ICollection<MaintenanceActivityEntity> Activities { get; set; } = new List<MaintenanceActivityEntity>();
        public virtual ICollection<MaintenanceScheduleAssetEntity> AssetLinks { get; set; } = new List<MaintenanceScheduleAssetEntity>();

        // ← اضافه: لیست WorkOrderهای ایجاد شده از این برنامه
        public virtual ICollection<WorkOrderEntity> WorkOrders { get; set; } = new List<WorkOrderEntity>();
        public virtual MaintenanceScheduleEntity? SourceSchedule { get; set; }
    }
}
