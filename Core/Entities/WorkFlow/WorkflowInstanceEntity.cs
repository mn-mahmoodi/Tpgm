
using Core.Enums;

namespace Core.Entities
{
    public class WorkflowInstanceEntity : BaseEntity
    {
        public int WorkflowDefinitionId { get; set; }

        public int DocumentId { get; set; }
        public int DocumentTypeId { get; set; }

        public WorkflowInstanceStatus Status { get; set; } = WorkflowInstanceStatus.Running;

        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        public int? ParentWorkflowInstanceId { get; set; }

        // روابط
        public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
        public virtual WorkflowInstanceEntity? ParentInstance { get; set; }
        public virtual ICollection<WorkflowInstanceEntity> ChildInstances { get; set; } = new List<WorkflowInstanceEntity>();
        public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
    }

    public enum WorkflowInstanceStatus : short
    {
        [EnumMeta("در حال اجرا")]
        Running = 550,

        [EnumMeta("تکمیل")]
        Completed = 551,

        [EnumMeta("لغو")]
        Cancelled = 552
    }
}
