
using Core.Enums;

namespace Core.Entities
{
    public class WorkflowInstanceEntity : BaseEntity
    {
        public int WorkflowDefinitionId { get; set; }
        public int DocumentId { get; set; }
        public int DocumentTypeId { get; set; }          // نوع سند
        public WorkflowInstanceStatus Status { get; set; } = WorkflowInstanceStatus.Running;   // ⭐ enum (WorkflowInstanceStatus) — smallint؛ جایگزین StatusId + navigation
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // ارتباط با فرآیند والد (برای زنجیره‌ای کردن)
        public int? ParentWorkflowInstanceId { get; set; }

        // روابط
        public virtual WorkflowDefinitionEntity Definition { get; set; } = null!;
        public virtual WorkflowInstanceEntity? ParentInstance { get; set; }
        public virtual ICollection<WorkflowInstanceEntity> ChildInstances { get; set; } = new List<WorkflowInstanceEntity>();
        public virtual ICollection<WorkflowTaskEntity> Tasks { get; set; } = new List<WorkflowTaskEntity>();
    }

    /// <summary>وضعیت نمونه گردش کار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkflowInstanceStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkflowInstanceStatus", Title = "وضعیت نمونه گردش کار", Description = "در حال اجرا، تکمیل، لغو")]
    public enum WorkflowInstanceStatus : short
    {
        [EnumMeta("در حال اجرا", Description = "گردش کار در حال اجرا")]
        Running = 550,
        [EnumMeta("تکمیل", Description = "گردش کار تکمیل شده")]
        Completed = 551,
        [EnumMeta("لغو", Description = "گردش کار لغو شده")]
        Cancelled = 552,
    }
}
