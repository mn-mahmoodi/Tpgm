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

        public int CategoryId { get; set; }          // SystemEnumTypes.TicketCategory
        public int PriorityId { get; set; }          // SystemEnumTypes.TicketPriority
        public int StatusId { get; set; }            // SystemEnumTypes.TicketStatus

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
        public virtual SystemEnumEntity Category { get; set; } = null!;
        public virtual SystemEnumEntity Priority { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? AssignedTo { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual WorkOrderEntity? WorkOrder { get; set; }

        public virtual ICollection<CommentEntity> Comments { get; set; } = new List<CommentEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }
}