
using Core.Enums;

namespace Core.Entities
{
    public class WorkflowTaskEntity : BaseEntity
    {
        public int WorkflowInstanceId { get; set; }
        public int WorkflowStepId { get; set; }

        public WorkflowTaskStatus Status { get; set; } = WorkflowTaskStatus.Pending;   // ⭐ enum (WorkflowTaskStatus) — smallint؛ جایگزین StatusId + navigation
        public DateTime? StartedDate { get; set; }
        public DateTime? CompletedDate { get; set; }

        // انتساب صریح
        public int? AssignedToId { get; set; }

        // نقش مورد نیاز برای انتساب غیرصریح (از Step گرفته می‌شود، اما برای سرعت کوئری ذخیره می‌شود)
        public int? RequiredRoleId { get; set; }

        // اطلاعات تکمیل (در صورت انجام)
        public int? ActionById { get; set; }
        public WorkflowActionType? ActionType { get; set; }   // ⭐ enum (WorkflowActionType) — smallint؛ جایگزین ActionTypeId + navigation
        public string? ActionComment { get; set; }
        public DateTime? ActionDate { get; set; }

        // خودارجاعی برای گام‌های موازی (زیرتسک‌ها)
        public int? ParentTaskId { get; set; }

        // روابط
        public virtual WorkflowInstanceEntity Instance { get; set; } = null!;
        public virtual WorkflowStepEntity Step { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual SystemEnumEntity? RequiredRole { get; set; }
        public virtual UserEntity? ActionBy { get; set; }
        public virtual WorkflowTaskEntity? ParentTask { get; set; }
        public virtual ICollection<WorkflowTaskEntity> ChildTasks { get; set; } = new List<WorkflowTaskEntity>();

        // اقدامات غیرتکمیل‌کننده (نظرات، درخواست اطلاعات)
        public virtual ICollection<WorkflowActionEntity> Actions { get; set; } = new List<WorkflowActionEntity>();
    }

    /// <summary>وضعیت تسک گردش کار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkflowTaskStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkflowTaskStatus", Title = "وضعیت تسک گردش کار", Description = "در انتظار، در حال انجام، تکمیل، لغو")]
    public enum WorkflowTaskStatus : short
    {
        [EnumMeta("در انتظار", Description = "منتظر انجام")]
        Pending = 560,
        [EnumMeta("در حال انجام", Description = "در دست انجام")]
        InProgress = 561,
        [EnumMeta("تکمیل", Description = "انجام شده")]
        Completed = 562,
        [EnumMeta("رد شده", Description = "رد شده از گردش")]
        Skipped = 563,
        [EnumMeta("لغو", Description = "لغو شده")]
        Cancelled = 564,
    }

}
