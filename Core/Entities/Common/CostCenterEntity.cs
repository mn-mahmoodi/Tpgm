
using Core.Enums;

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
        public CostCenterType Type { get; set; } = CostCenterType.Department;   // ⭐ enum (CostCenterType) — smallint؛ جایگزین TypeId + navigation

        public bool IsActive { get; set; } = true;

        // انبارک مرتبط (اختیاری)
        public int? SubStoreWarehouseId { get; set; }

        // والد (برای ساختار سلسله‌مراتبی)
        public int? ParentCostCenterId { get; set; }

        // مسئول مرکز هزینه
        public int? ManagerId { get; set; }

        // روابط
        public virtual WarehouseEntity? SubStoreWarehouse { get; set; }
        public virtual CostCenterEntity? ParentCostCenter { get; set; }
        public virtual UserEntity? Manager { get; set; }

        public virtual ICollection<CostCenterEntity> ChildCostCenters { get; set; } = new List<CostCenterEntity>();

        // مجموعه درخواست‌های کالا و حواله‌ها
        public virtual ICollection<MaterialRequisitionEntity> MaterialRequisitions { get; set; } = new List<MaterialRequisitionEntity>();
        public virtual ICollection<StockDocumentEntity> StockDocuments { get; set; } = new List<StockDocumentEntity>();
    }

    /// <summary>نوع مرکز هزینه. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «CostCenterType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("CostCenterType", Title = "نوع مرکز هزینه", Description = "دپارتمان، پروژه، واحد و ...")]
    public enum CostCenterType : short
    {
        [EnumMeta("دپارتمان", Description = "دپارتمان سازمانی")]
        Department = 530,
        [EnumMeta("پروژه", Description = "پروژه")]
        Project = 531,
        [EnumMeta("واحد", Description = "واحد تولیدی")]
        Unit = 532,
    }

}