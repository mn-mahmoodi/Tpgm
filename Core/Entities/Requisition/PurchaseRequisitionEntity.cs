
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// درخواست خرید (برای شارژ انبار یا تأمین درخواست کالا)
    /// </summary>
    public class PurchaseRequisitionEntity : BaseEntity, IOwnedByUnit
    {
        public string PurchaseRequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }
        public int StatusId { get; set; }            // SystemEnumTypes.PurchaseRequisitionStatus
        public int PriorityId { get; set; }          // SystemEnumTypes.RequisitionPriority

        public int PurposeId { get; set; }           // SystemEnumTypes.PurchaseRequisitionPurpose (Restock / FulfillRequisition)
        public int? WarehouseId { get; set; }        // برای شارژ انبار

        public string? Justification { get; set; }
        public DateTime? RequiredDate { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Notes { get; set; }

        public int? ReceivedDocumentId { get; set; } // رسید انبار پس از خرید

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity Priority { get; set; } = null!;
        public virtual SystemEnumEntity Purpose { get; set; } = null!;
        public virtual StockDocumentEntity? ReceivedDocument { get; set; }

        public virtual ICollection<PurchaseRequisitionItemEntity> Items { get; set; } = new List<PurchaseRequisitionItemEntity>();
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> MaterialRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }
}
