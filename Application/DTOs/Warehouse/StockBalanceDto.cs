namespace Application.DTOs.Warehouse
{
    public class StockBalanceDto : BaseDto<int>
    {
        public int CatalogItemId { get; set; }
        public int WarehouseId { get; set; }
        public int? StorageLocationId { get; set; }
        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        
        // Quantities
        public decimal QuantityOnHand { get; set; }
        public decimal QuantityReserved { get; set; }
        public decimal QuantityInTransit { get; set; }
        public decimal QuantityAvailable { get; set; }
        
        // Valuation
        public decimal UnitCost { get; set; }
        public string? CostMethod { get; set; }  // FIFO, LIFO, Average (string in entity)
        public decimal TotalValue { get; set; }
        
        // Tracking
        public DateTime LastReceiptDate { get; set; }
        public DateTime LastIssueDate { get; set; }
        public DateTime LastCountDate { get; set; }

        // Navigation (for response)
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? WarehouseName { get; set; }
        public string? StorageLocationName { get; set; }
    }
}

