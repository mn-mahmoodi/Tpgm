
using Core.Enums;

namespace Core.Entities
{
    public class CostCenterEntity : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public CostCenterType Type { get; set; } = CostCenterType.Department;
        public bool IsActive { get; set; } = true;

        public int? SubStoreWarehouseId { get; set; }
        public int? ParentCostCenterId { get; set; }
        public int? ManagerId { get; set; }

        public virtual WarehouseEntity? SubStoreWarehouse { get; set; }
        public virtual CostCenterEntity? ParentCostCenter { get; set; }
        public virtual UserEntity? Manager { get; set; }
        public virtual ICollection<CostCenterEntity> ChildCostCenters { get; set; } = new List<CostCenterEntity>();
        public virtual ICollection<MaterialRequisitionEntity> MaterialRequisitions { get; set; } = new List<MaterialRequisitionEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }

    public enum CostCenterType : short
    {
        [EnumMeta("دپارتمان")]
        Department = 530,

        [EnumMeta("پروژه")]
        Project = 531,

        [EnumMeta("واحد")]
        Unit = 532
    }

}