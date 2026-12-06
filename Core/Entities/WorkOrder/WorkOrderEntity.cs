

using Core.Entities.Asset;
using Core.Entities.WorkOrder;
using Core.Enums;

namespace Core.Entities
{
    public class WorkOrderEntity : BaseEntity, IOwnedByUnit
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public WorkOrderReason WorkOrderReason { get; set; } = WorkOrderReason.Failure;
        public MaintenanceType? MaintenanceType { get; set; }

        public int? TicketId { get; set; }                    // برای سازگاری (اختیاری)
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }

        public TicketPriority Priority { get; set; } = TicketPriority.Low;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Planned;

        public DateTime? ScheduledStart { get; set; }
        public DateTime? ScheduledEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }

        public Condition? ConditionBefore { get; set; }
        public Condition? ConditionAfter { get; set; }

        public string? IssuesFound { get; set; }
        public string? WorkPerformed { get; set; }
        public string? Notes { get; set; }

        public int? SupervisorId { get; set; }
        public int? WorkflowInstanceId { get; set; }

        // مالکیت
        public int OwnerOrgUnitId { get; set; }

        // روابط
        public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual TicketEntity? Ticket { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual UserEntity? Supervisor { get; set; }

        // چند تیکت می‌توانند به یک دستور کار تبدیل شوند
        public virtual ICollection<TicketEntity> SourceTickets { get; set; } = new List<TicketEntity>();

        public virtual ICollection<WorkOrderTaskEntity> Tasks { get; set; } = new List<WorkOrderTaskEntity>();
        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; } = new List<MaintenancePartUsageEntity>();
        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; } = new List<MaintenancePersonnelUsageEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
        public virtual ICollection<HSEClearanceEntity> HSEClearances { get; set; } = new List<HSEClearanceEntity>();
        public virtual ICollection<LoanTransactionEntity> Loans { get; set; } = new List<LoanTransactionEntity>();
    }

    public enum WorkOrderStatus : short
    {
        [EnumMeta("برنامه‌ریزی‌شده")]
        Planned = 360,

        [EnumMeta("در حال انجام")]
        InProgress = 361,

        [EnumMeta("در انتظار")]
        OnHold = 362,

        [EnumMeta("تکمیل‌شده")]
        Completed = 363,

        [EnumMeta("لغو‌شده")]
        Cancelled = 364
    }

    public enum WorkOrderReason : short
    {
        [EnumMeta("خرابی")]
        Failure = 460,

        [EnumMeta("درخواست کاربر")]
        UserRequest = 461,

        [EnumMeta("سرویس دوره‌ای")]
        PreventiveMaintenance = 462,

        [EnumMeta("بازرسی")]
        Inspection = 463,

        [EnumMeta("سایر")]
        Other = 464
    }

    public enum MaintenanceType : short
    {
        [EnumMeta("پیشگیرانه")]
        Preventive = 200,

        [EnumMeta("اصلاحی")]
        Corrective = 201,

        [EnumMeta("سرویس")]
        Service = 202,

        [EnumMeta("کالیبراسیون")]
        Calibration = 203,

        [EnumMeta("نظافت")]
        Cleaning = 204
    }
}
