
using Core.Enums;

namespace Core.Entities
{
    public class WorkflowTaskEntity : BaseEntity
    {
        public int WorkflowInstanceId { get; set; }
        public int WorkflowStepId { get; set; }

        public WorkflowTaskStatus Status { get; set; } = WorkflowTaskStatus.Pending;

        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        public int? AssignedToId { get; set; }
        public int? RequiredRoleId { get; set; }

        public int? ActionById { get; set; }
        public WorkflowActionType? ActionType { get; set; }
        public string? ActionComment { get; set; }
        public DateTime? ActionDate { get; set; }

        public int? ParentTaskId { get; set; }                    // برای تسک‌های موازی

        // روابط
        public virtual WorkflowInstanceEntity Instance { get; set; } = null!;
        public virtual WorkflowStepEntity Step { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual UserEntity? ActionBy { get; set; }
        public virtual WorkflowTaskEntity? ParentTask { get; set; }
        public virtual ICollection<WorkflowTaskEntity> ChildTasks { get; set; } = new List<WorkflowTaskEntity>();
        public virtual ICollection<WorkflowActionEntity> Actions { get; set; } = new List<WorkflowActionEntity>();
    }

    public enum WorkflowTaskStatus : short
    {
        [EnumMeta("در انتظار")]
        Pending = 560,

        [EnumMeta("در حال انجام")]
        InProgress = 561,

        [EnumMeta("تکمیل")]
        Completed = 562,

        [EnumMeta("رد شده")]
        Skipped = 563,

        [EnumMeta("لغو")]
        Cancelled = 564
    }

}
