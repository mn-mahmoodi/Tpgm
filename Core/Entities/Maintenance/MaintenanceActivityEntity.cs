using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// فعالیت قابل انجام در هر برنامه سرویس
    /// </summary>
    public class MaintenanceActivityEntity : BaseEntity
    {
        public int MaintenanceScheduleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public int? RequiredSkillLevelId { get; set; }   // SystemEnumTypes.SkillLevel
        public int SortOrder { get; set; }

        public virtual MaintenanceScheduleEntity Schedule { get; set; } = null!;
        public virtual ICollection<MaintenanceChecklistItemEntity> ChecklistItems { get; set; } = new List<MaintenanceChecklistItemEntity>();
    }
}
