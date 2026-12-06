using Core.Entities.Common;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.WorkOrder
{
    public class TicketEntity : BaseEntity, IOwnedByUnit
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TicketCategory Category { get; set; } = TicketCategory.General;
        public TicketPriority Priority { get; set; } = TicketPriority.Low;
        public TicketStatus Status { get; set; } = TicketStatus.New;

        public DateTime? DueDate { get; set; }

        public int? AssignedToId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }

        public string? Location { get; set; }                 // مکان مشاهده مشکل

        public int? WorkOrderId { get; set; }                 // پس از تبدیل به دستور کار

        public string? Resolution { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime? ClosedDate { get; set; }

        // مالکیت
        public int OwnerOrgUnitId { get; set; }

        public int? WorkflowInstanceId { get; set; }

        // روابط
        public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual WorkOrderEntity? WorkOrder { get; set; }

        public virtual ICollection<CommentEntity> Comments { get; set; } = new List<CommentEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }

    public enum TicketStatus : short
    {
        [EnumMeta("جدید")]
        New = 350,

        [EnumMeta("در حال بررسی")]
        Reviewing = 351,

        [EnumMeta("تخصیص‌یافته")]
        Assigned = 352,

        [EnumMeta("در حال انجام")]
        InProgress = 353,

        [EnumMeta("حل‌شده")]
        Resolved = 354,

        [EnumMeta("بسته‌شده")]
        Closed = 355
    }

    public enum TicketCategory : short
    {
        [EnumMeta("عمومی")]
        General = 330,

        [EnumMeta("خرابی")]
        Fault = 331,

        [EnumMeta("درخواست خدمات")]
        ServiceRequest = 332,

        [EnumMeta("حادثه")]
        Incident = 333
    }
}