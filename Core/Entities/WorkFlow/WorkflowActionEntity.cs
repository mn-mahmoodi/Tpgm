

namespace Core.Entities
{
    public class WorkflowActionEntity : BaseEntity
    {
        public int WorkflowTaskId { get; set; }
        public int ActionTypeId { get; set; }        // SystemEnumTypes.WorkflowActionType (Comment, RequestInfo, etc.)
        public int? ActionById { get; set; }
        public string? Comment { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public string? Metadata { get; set; }        // اطلاعات اضافی (JSON)

        public virtual WorkflowTaskEntity Task { get; set; } = null!;
        public virtual SystemEnumEntity ActionType { get; set; } = null!;
        public virtual UserEntity? ActionBy { get; set; }
    }
}
