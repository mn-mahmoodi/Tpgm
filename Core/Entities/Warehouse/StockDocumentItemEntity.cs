using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// ردیف سند انبار
    /// </summary>
    public class StockDocumentItemEntity : BaseEntity
    {
        public int StockDocumentId { get; set; }
        public int LineNumber { get; set; }
        public int CatalogId { get; set; }

        public decimal Quantity { get; set; }          // مثبت = رسید، منفی = حواله
        public decimal UnitCost { get; set; }
        public string? UnitOfMeasure { get; set; }

        public int? FromLocationId { get; set; }
        public int? ToLocationId { get; set; }
        public int? FromWarehouseId { get; set; }
        public int? ToWarehouseId { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumbers { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }

        public int? InventoryBalanceId { get; set; }   // موجودی قبل از تغییر

        // برای رسید
        public decimal? OrderedQuantity { get; set; }
        public decimal? AcceptedQuantity { get; set; }
        public decimal? RejectedQuantity { get; set; }
        public string? QualityRemarks { get; set; }

        public string? Notes { get; set; }

        [NotMapped]
        public decimal LineTotal => Math.Abs(Quantity) * UnitCost;

        public virtual StockDocumentEntity StockDocument { get; set; } = null!;
        public virtual CatalogEntity Catalog { get; set; } = null!;
        public virtual InventoryBalanceEntity? InventoryBalance { get; set; }
        public virtual LocationEntity? FromLocation { get; set; }
        public virtual LocationEntity? ToLocation { get; set; }
        public virtual WarehouseEntity? FromWarehouse { get; set; }
        public virtual WarehouseEntity? ToWarehouse { get; set; }
    }
}
