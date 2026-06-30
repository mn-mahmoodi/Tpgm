using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// آیتم چک‌لیست برای هر فعالیت
    /// </summary>
    public class MaintenanceChecklistItemEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ExpectedValue { get; set; }
        public string? Unit { get; set; }
        public bool IsMandatory { get; set; } = true;
        public int SortOrder { get; set; }

        public virtual MaintenanceActivityEntity Activity { get; set; } = null!;
    }
}
