

using Core.Enums;

namespace Core.Entities
{
    /// <summary>
    /// فعالیت / تسک در دستور کار
    /// </summary>
    public class WorkOrderTaskEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public string Description { get; set; } = string.Empty;

        public int? AssignedToId { get; set; }
        public WorkOrderTaskStatus Status { get; set; } = WorkOrderTaskStatus.Pending;   // ⭐ enum (WorkOrderTaskStatus) — smallint؛ جایگزین StatusId + navigation

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public string? CompletionNotes { get; set; }

        public int? MaintenanceActivityResultId { get; set; }

        // ===== پیوند با فعالیت نگهداری (برای ایجاد خودکار نتیجه) =====
        public int? MaintenanceActivityId { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }

    /// <summary>وضعیت تسک. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkOrderTaskStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkOrderTaskStatus", Title = "وضعیت تسک", Description = "در انتظار، در حال انجام، تکمیل، لغو")]
    public enum WorkOrderTaskStatus : short
    {
        [EnumMeta("در انتظار", Description = "منتظر شروع")]
        Pending = 370,
        [EnumMeta("در حال انجام", Description = "در دست اجرا")]
        InProgress = 371,
        [EnumMeta("تکمیل‌شده", Description = "انجام شده")]
        Completed = 372,
        [EnumMeta("لغو‌شده", Description = "لغو شده")]
        Cancelled = 373,
    }
}
