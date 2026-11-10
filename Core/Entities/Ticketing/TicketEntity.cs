using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// تیکت (شامل درخواست خدمات، خرابی، عمومی)
    /// </summary>
    public class TicketEntity : BaseEntity, IOwnedByUnit
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TicketCategory Category { get; set; } = TicketCategory.General;   // ⭐ enum (TicketCategory) — smallint؛ جایگزین CategoryId + navigation
        public TicketPriority Priority { get; set; } = TicketPriority.Low;   // ⭐ enum (TicketPriority) — smallint؛ جایگزین PriorityId + navigation
        public TicketStatus Status { get; set; } = TicketStatus.New;   // ⭐ enum (TicketStatus) — smallint؛ جایگزین StatusId + navigation

        public DateTime? DueDate { get; set; }

        public int? AssignedToId { get; set; }
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }

        public string? Location { get; set; }        // مکان خرابی
        public int? WorkOrderId { get; set; }        // ارجاع به WorkOrder

        public string? Resolution { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime? ClosedDate { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }

        public int? CreatedById { get; set; }
        public int? WorkflowInstanceId { get; set; }
        public virtual WorkflowInstanceEntity? WorkflowInstance { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual WorkOrderEntity? WorkOrder { get; set; }

        public virtual ICollection<CommentEntity> Comments { get; set; } = new List<CommentEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }

    /// <summary>وضعیت تیکت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TicketStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TicketStatus", Title = "وضعیت تیکت", Description = "جدید، در حال بررسی، تخصیص، در حال انجام، حل، بسته")]
    public enum TicketStatus : short
    {
        [EnumMeta("جدید", Description = "ثبت شده جدید")]
        New = 350,
        [EnumMeta("در حال بررسی", Description = "در دست بررسی")]
        Reviewing = 351,
        [EnumMeta("تخصیص‌یافته", Description = "به مسئول تخصیص داده شده")]
        Assigned = 352,
        [EnumMeta("در حال انجام", Description = "در دست اقدام")]
        InProgress = 353,
        [EnumMeta("حل‌شده", Description = "برطرف شده")]
        Resolved = 354,
        [EnumMeta("بسته‌شده", Description = "بسته شده")]
        Closed = 355,
    }

    /// <summary>دسته‌بندی تیکت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «TicketCategory»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("TicketCategory", Title = "دسته‌بندی تیکت", Description = "عمومی، خرابی، درخواست خدمات")]
    public enum TicketCategory : short
    {
        [EnumMeta("عمومی", Description = "درخواست عمومی")]
        General = 330,
        [EnumMeta("خرابی", Description = "گزارش خرابی")]
        Fault = 331,
        [EnumMeta("درخواست خدمات", Description = "درخواست خدمات و پشتیبانی")]
        ServiceRequest = 332,
        [EnumMeta("حادثه", Description = "گزارش حادثه")]
        Incident = 333,
    }

}