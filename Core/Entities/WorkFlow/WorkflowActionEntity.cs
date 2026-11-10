

using Core.Enums;

namespace Core.Entities
{
    public class WorkflowActionEntity : BaseEntity
    {
        public int WorkflowTaskId { get; set; }
        public WorkflowActionType ActionType { get; set; } = WorkflowActionType.Approved;   // ⭐ enum (WorkflowActionType) — smallint؛ جایگزین ActionTypeId + navigation
        public int? ActionById { get; set; }
        public string? Comment { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public string? Metadata { get; set; }        // اطلاعات اضافی (JSON)

        public virtual WorkflowTaskEntity Task { get; set; } = null!;
        public virtual UserEntity? ActionBy { get; set; }
    }
}
