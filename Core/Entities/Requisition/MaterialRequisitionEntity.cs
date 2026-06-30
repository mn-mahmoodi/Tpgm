

namespace Core.Entities
{
    /// <summary>
    /// درخواست کالا از انبار
    /// </summary>
    public class MaterialRequisitionEntity : BaseEntity
    {
        public string RequisitionNumber { get; set; } = string.Empty;
        public DateTime RequisitionDate { get; set; } = DateTime.UtcNow;

        public int RequesterId { get; set; }
        public int? DepartmentId { get; set; }
        public int? CostCenterId { get; set; }
        public int StatusId { get; set; }            // SystemEnumTypes.RequisitionStatus
        public int PriorityId { get; set; }          // SystemEnumTypes.RequisitionPriority
        public int? WarehouseId { get; set; }

        public string? DeliveryAddress { get; set; }
        public DateTime? RequiredDate { get; set; }
        public string? Notes { get; set; }

        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public virtual UserEntity Requester { get; set; } = null!;
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual SystemEnumEntity Priority { get; set; } = null!;
        public virtual CostCenterEntity? CostCenter { get; set; }
        public virtual ICollection<MaterialRequisitionItemEntity> Items { get; set; } = new List<MaterialRequisitionItemEntity>();
        public virtual ICollection<StockDocumentEntity> IssuedDocuments { get; set; } = new List<StockDocumentEntity>();

        // رابطه چندبه‌چند با PurchaseRequisition
        public virtual ICollection<PurchaseRequisitionMaterialRequisitionEntity> PurchaseRequisitionLinks { get; set; } = new List<PurchaseRequisitionMaterialRequisitionEntity>();
    }








}