
namespace Core.Entities
{
    public class WorkflowInstanceEntity : BaseEntity
    {
        public int WorkflowDefinitionId { get; set; }
        public int DocumentId { get; set; }
        public int DocumentTypeId { get; set; }          // نوع سند
        public int StatusId { get; set; }                // Running, Completed, Cancelled
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // ارتباط با فرآیند والد (برای زنجیره‌ای کردن)
        public int? ParentWorkflowInstanceId { get; set; }

        // روابط
        public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual WorkflowInstanceEntity? ParentInstance { get; set; }
        public virtual ICollection<WorkflowInstanceEntity> ChildInstances { get; set; } = new List<WorkflowInstanceEntity>();
        public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
    }
}
