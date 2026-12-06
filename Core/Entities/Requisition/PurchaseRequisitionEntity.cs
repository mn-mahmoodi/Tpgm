
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{
    public class PurchaseRequisitionEntity : BaseEntity, IOwnedByUnit
    {
        public string PurchaseRequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }
        public int OwnerOrgUnitId { get; set; }

        public PurchaseRequisitionStatus Status { get; set; } = PurchaseRequisitionStatus.Draft;
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;
        public PurchaseRequisitionPurpose Purpose { get; set; } = PurchaseRequisitionPurpose.Restock;

        public int? WarehouseId { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredDate { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Notes { get; set; }

        public int? ReceivedDocumentId { get; set; }

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual StockDocumentEntity? ReceivedDocument { get; set; }

        public virtual ICollection<PurchaseRequisitionItemEntity> Items { get; set; } = new List<PurchaseRequisitionItemEntity>();
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> MaterialRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }





    public enum PurchaseRequisitionStatus : short
    {
        [EnumMeta("پیش‌نویس")]
        Draft = 400,

        [EnumMeta("تأیید")]
        Approved = 401,

        [EnumMeta("خریداری‌شده")]
        Purchased = 402,

        [EnumMeta("لغو")]
        Cancelled = 403
    }

    public enum PurchaseRequisitionPurpose : short
    {
        [EnumMeta("شارژ انبار")]
        Restock = 410,

        [EnumMeta("تأمین درخواست کالا")]
        FulfillRequisition = 411
    }
}
