

namespace Core.Entities
{
    public class WorkflowStepEntity : BaseEntity
    {
        public int WorkflowDefinitionId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int StepOrder { get; set; }

        public int? ParentStepId { get; set; }                    // برای ساختار سلسله‌مراتبی

        public string? EntryCondition { get; set; }               // شرط ورود (مثلاً Amount > 1000)

        public int? RequiredRoleId { get; set; }
        public int? RequiredClaimId { get; set; }

        public bool IsParallel { get; set; } = false;
        public int? TimeoutHours { get; set; }

        // روابط
        public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
        public virtual WorkflowStepEntity? ParentStep { get; set; }
        public virtual ICollection<WorkflowStepEntity> ChildSteps { get; set; } = new List<WorkflowStepEntity>();
        public virtual ICollection<WorkflowTransitionEntity> Transitions { get; set; } = new List<WorkflowTransitionEntity>();
        public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
    }
}
