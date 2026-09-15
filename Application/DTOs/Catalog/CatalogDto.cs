using Application.DTOs.Common;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    public class CatalogDto : BaseDto<int>
    {
        // Identification
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // Classification
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int EntryTypeId { get; set; }
        public EntryType EntryType { get; set; }
        public int CirculationModeId { get; set; }
        public CirculationMode CirculationMode { get; set; }

        // Physical Properties
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // Library/Document Properties
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? ISBN { get; set; }
        public string? ISSN { get; set; }
        public string? DOI { get; set; }
        public string? Language { get; set; }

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

        // Extended Metadata (maintenance activities, etc.)
        public string? ExtendedMetadataJson { get; set; }

        // Navigation (for response)
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public List<CatalogAttributeValueDto>? AttributeValues { get; set; }
        public string? PrimaryImageUrl { get; set; }
    }
}

