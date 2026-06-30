namespace Application.DTOs.Warehouse
{
    public class StockDocumentItemDto : BaseDto<int>
    {
        public int StockDocumentId { get; set; }
        public int CatalogItemId { get; set; }
        public int? StorageLocationId { get; set; }
        public int? AssetId { get; set; }
        
        // Quantities
        public decimal Quantity { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal AcceptedQuantity { get; set; }
        public decimal RejectedQuantity { get; set; }
        
        // Tracking
        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        
        // Valuation
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }
        
        // Notes
        public string? Notes { get; set; }
        public string? RejectionReason { get; set; }

        // Navigation (for response)
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? StorageLocationName { get; set; }
        public string? AssetNumber { get; set; }
    }
}

