
namespace Core.Entities
{
    public class WorkflowTaskEntity : BaseEntity
    {
        public int WorkflowInstanceId { get; set; }
        public int WorkflowStepId { get; set; }

        public int StatusId { get; set; }                // Pending, InProgress, Completed, Skipped, Cancelled
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // انتساب صریح
        public int? AssignedToId { get; set; }

        // نقش مورد نیاز برای انتساب غیرصریح (از Step گرفته می‌شود، اما برای سرعت کوئری ذخیره می‌شود)
        public int? RequiredRoleId { get; set; }

        // اطلاعات تکمیل (در صورت انجام)
        public int? ActionById { get; set; }
        public int? ActionTypeId { get; set; }
        public string? ActionComment { get; set; }
        public DateTime? ActionDate { get; set; }

        // خودارجاعی برای گام‌های موازی (زیرتسک‌ها)
        public int? ParentTaskId { get; set; }

        // روابط
        public virtual WorkflowInstanceEntity Instance { get; set; } = null!;
        public virtual WorkflowStepEntity Step { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual SystemEnumEntity? RequiredRole { get; set; }
        public virtual UserEntity? ActionBy { get; set; }
        public virtual SystemEnumEntity? ActionType { get; set; }
        public virtual WorkflowTaskEntity? ParentTask { get; set; }
        public virtual ICollection<WorkflowTaskEntity> ChildTasks { get; set; } = new List<WorkflowTaskEntity>();

        // اقدامات غیرتکمیل‌کننده (نظرات، درخواست اطلاعات)
        public virtual ICollection<WorkflowActionEntity> Actions { get; set; } = new List<WorkflowActionEntity>();
    }
}
