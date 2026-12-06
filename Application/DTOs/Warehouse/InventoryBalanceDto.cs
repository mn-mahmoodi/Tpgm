using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Warehouse
{
    public class InventoryBalanceDto : BaseDto
    {
        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public int? LocationId { get; set; }
        public string? LocationName { get; set; }

        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }

        public decimal QuantityOnHand { get; set; }
        public decimal QuantityReserved { get; set; }
        public decimal QuantityInTransit { get; set; }
        public decimal QuantityAvailable { get; set; }

        public decimal UnitCost { get; set; }
        public string? CostMethod { get; set; }
        public decimal TotalValue { get; set; }

        public DateTime? LastReceiptDate { get; set; }
        public DateTime? LastIssueDate { get; set; }
        public DateTime? LastCountDate { get; set; }
    }

    public class InventoryBalanceListDto : BaseDto
    {
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }
        public string? WarehouseName { get; set; }
        public string? LocationName { get; set; }
        public string? BatchNumber { get; set; }
        public decimal QuantityOnHand { get; set; }
        public decimal QuantityAvailable { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; }
    }
}
