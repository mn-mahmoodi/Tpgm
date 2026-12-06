using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class PhysicalInventoryDto : BaseDto
    {
        public string CountNumber { get; set; } = string.Empty;
        public DateTime CountDate { get; set; }

        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public int? LocationId { get; set; }
        public string? LocationName { get; set; }

        public InventoryCountType CountType { get; set; }
        public string? CountTypeName { get; set; }

        public InventoryCountStatus Status { get; set; }
        public string? StatusName { get; set; }

        public bool IsBlindCount { get; set; }

        public int TotalItemsCounted { get; set; }
        public int ItemsWithVariance { get; set; }
        public decimal TotalVarianceValue { get; set; }
        public decimal VariancePercentage { get; set; }

        public string? Remarks { get; set; }
        public string? Conclusion { get; set; }

        public List<PhysicalInventoryItemDto> Items { get; set; } = new();
    }

    public class PhysicalInventoryListDto : BaseDto
    {
        public string CountNumber { get; set; } = string.Empty;
        public DateTime CountDate { get; set; }
        public string? WarehouseName { get; set; }
        public InventoryCountType CountType { get; set; }
        public string? CountTypeName { get; set; }
        public InventoryCountStatus Status { get; set; }
        public string? StatusName { get; set; }
        public int ItemsWithVariance { get; set; }
        public decimal TotalVarianceValue { get; set; }
    }

    public class PhysicalInventoryItemDto : BaseDto
    {
        public int PhysicalInventoryId { get; set; }
        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public decimal SystemQuantity { get; set; }
        public decimal PhysicalQuantity { get; set; }
        public decimal Variance { get; set; }
        public decimal VarianceValue { get; set; }
        public decimal UnitCost { get; set; }

        public VarianceResolution? VarianceResolution { get; set; }
        public string? VarianceResolutionName { get; set; }

        public Condition? ItemCondition { get; set; }
        public string? ItemConditionName { get; set; }

        public string? BatchNumber { get; set; }
        public string? Remarks { get; set; }
    }
}

