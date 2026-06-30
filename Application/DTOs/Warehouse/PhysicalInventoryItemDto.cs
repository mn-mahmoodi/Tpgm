namespace Application.DTOs.Warehouse
{
    public class PhysicalInventoryItemDto : BaseDto<int>
    {
        public int PhysicalInventoryId { get; set; }
        public int CatalogItemId { get; set; }
        public int? StorageLocationId { get; set; }
        public string? BatchNumber { get; set; }
        public string? LotNumber { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal CountedQuantity { get; set; }
        public decimal Variance { get; set; }
        public decimal VarianceValue { get; set; }
        public decimal UnitCost { get; set; }
        public string? Notes { get; set; }
        public bool IsAdjusted { get; set; }
        public int? AdjustmentId { get; set; }

        // Navigation (for response)
        public string? CatalogItemCode { get; set; }
        public string? CatalogItemTitle { get; set; }
        public string? StorageLocationName { get; set; }
    }
}

