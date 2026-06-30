using Application.DTOs.Common;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    /// <summary>
    /// DTO for warehouse catalog items (goods, materials, spare parts, etc.)
    /// </summary>
    public class WarehouseCatalogItemDto : BaseDto<int>
    {
        // Catalog Type - always Warehouse
        public CatalogType Type { get; set; } = CatalogType.Warehouse;

        // Identification
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // Classification
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public EntryType EntryType { get; set; }
        public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;

        // Physical Properties
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // Warehouse Properties
        public string? Manufacturer { get; set; }
        public string? ManufacturerPartNumber { get; set; }
        public string? SupplierPartNumber { get; set; }
        public string? UNSPSC { get; set; }

        // Inventory Control
        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        // Stock Management
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public int ReorderPoint { get; set; }
        public int LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }
        
        // Primary Warehouse & Initial Inventory
        public int? PrimaryWarehouseId { get; set; }
        public decimal? InitialQuantity { get; set; }
        public decimal? InitialUnitCost { get; set; }

        // Status
        public bool IsActive { get; set; } = true;
        public bool IsObsolete { get; set; }
        public DateTime? ObsoleteDate { get; set; }
        public string? ReplacementCode { get; set; }

        // Navigation (for response)
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public List<CatalogAttributeValueDto>? AttributeValues { get; set; }
        public List<AttachmentDto>? Attachments { get; set; }
        public string? PrimaryImageUrl { get; set; }
    }
}

