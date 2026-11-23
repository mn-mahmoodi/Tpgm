// Application/DTOs/Catalog/CatalogCreateDto.cs
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    /// <summary>DTO ایجاد — بدون فیلدهای سیستمی/حسابرسی</summary>
    public class CatalogCreateDto
    {
        public CatalogType Type { get; set; } = CatalogType.Materials;
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;

        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        public int? PrimaryWarehouseId { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReorderPoint { get; set; }
        public int? LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        public bool IsActive { get; set; } = true;
        public string? ExtendedMetadataJson { get; set; }

        // موجودی اولیه اختیاری (سند افتتاحیه)
        public decimal? InitialQuantity { get; set; }
        public decimal? InitialUnitCost { get; set; }
    }
}