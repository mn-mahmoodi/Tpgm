

using Core.Enums;

namespace Core.Entities
{
    public class WorkOrderEntity : BaseEntity, IOwnedByUnit
    {
        // ===== اطلاعات پایه =====
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // ===== علت و نوع =====
        public WorkOrderReason WorkOrderReason { get; set; } = WorkOrderReason.Failure;   // ⭐ enum (WorkOrderReason) — smallint؛ جایگزین WorkOrderReasonId + navigation
        public MaintenanceType? MaintenanceType { get; set; }   // ⭐ enum (MaintenanceType) — smallint؛ جایگزین MaintenanceTypeId + navigation

        // ===== ارجاعات =====
        public int? TicketId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        /// <summary>⚠️ MaintenanceScheduleEntity در مدل فعلی وجود ندارد؛ فقط ستون نگه داشته شده (بدون navigation) تا داده از دست نرود. تصمیم: حذف ستون یا بازگرداندن انتیتی.</summary>
        public int? MaintenanceScheduleId { get; set; }

        // ===== اولویت و وضعیت =====
        public TicketPriority Priority { get; set; } = TicketPriority.Low;   // ⭐ enum (TicketPriority) — smallint؛ جایگزین PriorityId + navigation
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Planned;   // ⭐ enum (WorkOrderStatus) — smallint؛ جایگزین StatusId + navigation

        // ===== زمان‌بندی =====
        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        // ===== شرایط قبل و بعد =====
        public Condition? ConditionBefore { get; set; }   // ⭐ enum (Condition) — smallint؛ جایگزین ConditionBeforeId + navigation
        public Condition? ConditionAfter { get; set; }   // ⭐ enum (Condition) — smallint؛ جایگزین ConditionAfterId + navigation

        // ===== اطلاعات تکمیلی =====
        public string? IssuesFound { get; set; }        // مشکلات یافت شده
        public string? WorkPerformed { get; set; }      // کار انجام شده
        public string? Notes { get; set; }

        // ===== مسئول =====
        public int? SupervisorId { get; set; }          // User
        public int? WorkflowInstanceId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }

        // ===== روابط =====
        public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }

        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual TicketEntity? Ticket { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual UserEntity? Supervisor { get; set; }

        // ===== مجموعه‌ها =====
        public virtual ICollection<WorkOrderTaskEntity> Tasks { get; set; } = new List<WorkOrderTaskEntity>();
        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
            = new List<MaintenancePartUsageEntity>();
        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
            = new List<MaintenancePersonnelUsageEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
        public virtual ICollection<HSEClearanceEntity> HSEClearances { get; set; } = new List<HSEClearanceEntity>();
    }

    /// <summary>وضعیت دستور کار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkOrderStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkOrderStatus", Title = "وضعیت دستور کار", Description = "برنامه‌ریزی، در حال انجام، در انتظار، تکمیل، لغو")]
    public enum WorkOrderStatus : short
    {
        [EnumMeta("برنامه‌ریزی‌شده", Description = "زمان‌بندی شده")]
        Planned = 360,
        [EnumMeta("در حال انجام", Description = "در دست اجرا")]
        InProgress = 361,
        [EnumMeta("در انتظار", Description = "متوقف شده")]
        OnHold = 362,
        [EnumMeta("تکمیل‌شده", Description = "با موفقیت انجام شده")]
        Completed = 363,
        [EnumMeta("لغو‌شده", Description = "لغو شده")]
        Cancelled = 364,
    }

    /// <summary>دلیل صدور دستور کار. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «WorkOrderReason»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("WorkOrderReason", Title = "دلیل صدور دستور کار", Description = "خرابی، درخواست کاربر، سرویس دوره‌ای، بازرسی، سایر")]
    public enum WorkOrderReason : short
    {
        [EnumMeta("خرابی", Description = "خرابی تجهیز")]
        Failure = 460,
        [EnumMeta("درخواست کاربر", Description = "درخواست کاربر")]
        UserRequest = 461,
        [EnumMeta("سرویس دوره‌ای", Description = "نگهداری پیشگیرانه")]
        PreventiveMaintenance = 462,
        [EnumMeta("بازرسی", Description = "بازرسی دوره‌ای")]
        Inspection = 463,
        [EnumMeta("سایر", Description = "سایر دلایل")]
        Other = 464,
    }

    /// <summary>نوع نگهداری. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceType", Title = "نوع نگهداری", Description = "پیشگیرانه، اصلاحی، سرویس و ...")]
    public enum MaintenanceType : short
    {
        [EnumMeta("پیشگیرانه", Description = "انجام سرویس دوره‌ای برای جلوگیری از خرابی")]
        Preventive = 200,
        [EnumMeta("اصلاحی", Description = "تعمیر پس از خرابی")]
        Corrective = 201,
        [EnumMeta("سرویس", Description = "سرویس دوره‌ای و بررسی")]
        Service = 202,
        [EnumMeta("کالیبراسیون", Description = "تنظیم و کالیبره کردن")]
        Calibration = 203,
        [EnumMeta("نظافت", Description = "تمیزکاری و نظافت")]
        Cleaning = 204,
    }
}
