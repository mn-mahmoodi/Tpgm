using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    /// <summary>
    /// نتیجه چک‌لیست برای هر نمونه سرویس
    /// </summary>
    public class MaintenanceChecklistResultEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public int? WorkOrderTaskId { get; set; }
        public int ChecklistItemId { get; set; }
        public string? Value { get; set; }
        public bool IsPassed { get; set; }
        public string? Remarks { get; set; }
        public int? CheckedById { get; set; }
        public DateTime? CheckedDate { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual WorkOrderTaskEntity WorkOrderTask { get; set; } = null!;
        public virtual MaintenanceChecklistItemEntity ChecklistItem { get; set; } = null!;
        public virtual UserEntity? CheckedBy { get; set; }
    }
}
