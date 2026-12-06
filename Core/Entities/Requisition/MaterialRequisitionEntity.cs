

using Core.Enums;

namespace Core.Entities
{
    public class MaterialRequisitionEntity : BaseEntity, IOwnedByUnit
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }
        public int OwnerOrgUnitId { get; set; }
        public int? CostCenterId { get; set; }

        public RequisitionStatus Status { get; set; } = RequisitionStatus.Draft;
        public RequisitionPriority Priority { get; set; } = RequisitionPriority.Low;

        public int? WarehouseId { get; set; }
        public string? DeliveryAddress { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual CostCenterEntity? CostCenter { get; set; }

        public virtual ICollection<MaterialRequisitionItemEntity> Items { get; set; } = new List<MaterialRequisitionItemEntity>();
        public virtual ICollection<StockDocumentEntity> IssuedDocuments { get; set; } = new List<StockDocumentEntity>();
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> PurchaseRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }



    public enum RequisitionStatus : short
    {
        [EnumMeta("پیش‌نویس")]
        Draft = 380,

        [EnumMeta("تأیید")]
        Approved = 381,

        [EnumMeta("تخصیص‌یافته")]
        Allocated = 382,

        [EnumMeta("صادرشده")]
        Issued = 383,

        [EnumMeta("لغو")]
        Cancelled = 384
    }

}