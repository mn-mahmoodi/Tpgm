
namespace Core.Entities
{
    public class WorkflowTransitionEntity : BaseEntity
    {
        public int FromStepId { get; set; }
        public int? ToStepId { get; set; }                        // null = پایان فرآیند

        public string? ConditionExpression { get; set; }          // مثلاً ActionType == "Approved"
        public int? Priority { get; set; }
        public string? Label { get; set; }                        // تأیید / رد / بازگشت و ...

        public virtual WorkflowStepEntity FromStep { get; set; } = null!;
        public virtual WorkflowStepEntity? ToStep { get; set; }
    }
}
