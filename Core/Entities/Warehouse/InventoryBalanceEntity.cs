using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// موجودی لحظه‌ای (جایگزین StockBalance)
    /// </summary>
    public class InventoryBalanceEntity : BaseEntity
    {
        public int CatalogId { get; set; }
        public int WarehouseId { get; set; }
        public int? LocationId { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public int? AssetId { get; set; }          // برای کالاهای سریالی

        public decimal QuantityOnHand { get; set; }
        public decimal QuantityReserved { get; set; }
        public decimal QuantityInTransit { get; set; }

        public decimal UnitCost { get; set; }
        public string? CostMethod { get; set; }    // FIFO, LIFO, Average

        public DateTime LastReceiptDate { get; set; }
        public DateTime LastIssueDate { get; set; }
        public DateTime LastCountDate { get; set; }

        [NotMapped]
        public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;

        [NotMapped]
        public decimal TotalValue => QuantityOnHand * UnitCost;

        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual WarehouseEntity Warehouse { get; set; } = null!;
        public virtual LocationEntity? StorageLocation { get; set; }
        public virtual AssetEntity? Asset { get; set; }
    }
}
