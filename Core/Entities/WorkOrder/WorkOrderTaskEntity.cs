

namespace Core.Entities
{
    /// <summary>
    /// فعالیت / تسک در دستور کار
    /// </summary>
    public class WorkOrderTaskEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public string Description { get; set; } = string.Empty;

        public int? AssignedToId { get; set; }
        public int StatusId { get; set; }            // SystemEnumTypes.WorkOrderTaskStatus

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string? CompletionNotes { get; set; }

        public int? MaintenanceActivityResultId { get; set; }

        // ===== پیوند با فعالیت نگهداری (برای ایجاد خودکار نتیجه) =====
        public int? MaintenanceActivityId { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }
}
