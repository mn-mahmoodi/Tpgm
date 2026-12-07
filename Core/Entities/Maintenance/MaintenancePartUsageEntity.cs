using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class MaintenancePartUsageEntity : BaseEntity
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }

        [MaxLength(100)]
        public string? BatchNumber { get; set; }

        public int? SerialAssetId { get; set; }
        public int? WarehouseId { get; set; }
        public int? StockTransactionId { get; set; }

        public string? Remarks { get; set; }

        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual AssetEntity? SerialAsset { get; set; }
        public virtual WarehouseEntity? Warehouse { get; set; }
    }


}