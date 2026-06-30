
namespace Core.Entities
{
    /// <summary>
    /// مراکز هزینه سازمان (واحد، دپارتمان، پروژه و ...)
    /// </summary>
    public class CostCenterEntity : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // نوع مرکز هزینه (از SystemEnumTypes.CostCenterType)
        public int TypeId { get; set; }

        public bool IsActive { get; set; } = true;

        // انبارک مرتبط (اختیاری)
        public int? SubStoreWarehouseId { get; set; }

        // والد (برای ساختار سلسله‌مراتبی)
        public int? ParentCostCenterId { get; set; }

        // مسئول مرکز هزینه
        public int? ManagerId { get; set; }

        // روابط
        public virtual SystemEnumEntity Type { get; set; } = null!;
        public virtual WarehouseEntity? SubStoreWarehouse { get; set; }
        public virtual CostCenterEntity? ParentCostCenter { get; set; }
        public virtual UserEntity? Manager { get; set; }

        public virtual ICollection<CostCenterEntity> ChildCostCenters { get; set; } = new List<CostCenterEntity>();

        // مجموعه درخواست‌های کالا و حواله‌ها
        public virtual ICollection<MaterialRequisitionEntity> MaterialRequisitions { get; set; } = new List<MaterialRequisitionEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }
}