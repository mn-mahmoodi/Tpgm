using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// مصرف قطعه در WorkOrder یا MaintenanceActivityResult.
    /// فقط یکی از WorkOrderId یا MaintenanceActivityResultId مقدار می‌گیرد.
    /// </summary>
    public class MaintenancePartUsageEntity : BaseEntity
    {
        // ===== مالکیت (فقط یکی) =====
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        // ===== اطلاعات قطعه =====
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }

        [MaxLength(100)]
        public string? BatchNumber { get; set; }

        /// <summary>اگر قطعه سریال‌دار است، ارجاع به Asset (یا InventoryItem در فاز بعد).</summary>
        public int? SerialAssetId { get; set; }

        // ===== انبار (در فاز بعد به انتیتی متصل می‌شود) =====
        public int? WarehouseId { get; set; }
        public int? StockTransactionId { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual WorkOrderEntity? WorkOrder { get; set; }
        public virtual MaintenanceActivityResultEntity? MaintenanceActivityResult { get; set; }
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual AssetEntity? SerialAsset { get; set; }
    }
}