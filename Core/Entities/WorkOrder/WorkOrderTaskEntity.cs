

using Core.Enums;

namespace Core.Entities
{
    public class WorkOrderTaskEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public string Description { get; set; } = string.Empty;

        public int? AssignedToId { get; set; }
        public WorkOrderTaskStatus Status { get; set; } = WorkOrderTaskStatus.Pending;

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string? CompletionNotes { get; set; }

        public int? MaintenanceActivityId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }

    public enum WorkOrderTaskStatus : short
    {
        [EnumMeta("در انتظار")]
        Pending = 370,

        [EnumMeta("در حال انجام")]
        InProgress = 371,

        [EnumMeta("تکمیل‌شده")]
        Completed = 372,

        [EnumMeta("لغو‌شده")]
        Cancelled = 373
    }
}
