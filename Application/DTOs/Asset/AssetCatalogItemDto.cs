using Application.DTOs.Common;
using Core.Enums;

namespace Application.DTOs.Asset
{
    /// <summary>
    /// DTO for asset catalog items (equipment, tools, machinery, etc.)
    /// </summary>
    public class AssetCatalogItemDto : BaseDto<int>
    {
        // Catalog Type - always Asset
        public CatalogType Type { get; set; } = CatalogType.Asset;

        // Identification
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // Classification
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public EntryType EntryType { get; set; }
        public CirculationMode CirculationMode { get; set; } = CirculationMode.Returnable;

        // Physical Properties
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // Asset Properties
        public string? Manufacturer { get; set; }
        public string? ManufacturerPartNumber { get; set; }
        public string? SupplierPartNumber { get; set; }
        public string? ModelNumber { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? WarrantyPeriod { get; set; }
        public string? MaintenanceSchedule { get; set; }

        // Inventory Control
        public bool TrackIndividualUnits { get; set; } = true;
        public bool TrackSerialNumbers { get; set; } = true;
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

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

