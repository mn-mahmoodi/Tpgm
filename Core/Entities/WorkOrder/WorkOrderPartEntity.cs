
namespace Core.Entities
{
    /// <summary>
    /// قطعات مصرفی در یک WorkOrder
    /// </summary>
    public class WorkOrderPartEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public int CatalogId { get; set; }        // ارجاع به Catalog (کدینگ مواد)
        public decimal Quantity { get; set; }     // تعداد مصرف‌شده
        public decimal UnitCost { get; set; }     // قیمت واحد در زمان مصرف (برای بایگانی)
        public string? Remarks { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
    }
}
