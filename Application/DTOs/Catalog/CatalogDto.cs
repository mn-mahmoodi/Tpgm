// Application/DTOs/Catalog/CatalogDto.cs
using Application.DTOs.Common;
using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Catalog
{

        // ===================== Catalog =====================
        public class CatalogDto : BaseDto
        {
            public CatalogType Type { get; set; }
            public string? TypeName { get; set; }

            public string Code { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string? AlternateCodes { get; set; }

            public int CategoryId { get; set; }
            public string? CategoryName { get; set; }
            public int? SubCategoryId { get; set; }
            public string? SubCategoryName { get; set; }

            public CirculationMode CirculationMode { get; set; }
            public string? CirculationModeName { get; set; }

            public int OwnerOrgUnitId { get; set; }
            public string? OwnerOrgUnitName { get; set; }
            public VisibilityLevel Visibility { get; set; }
            public string? VisibilityName { get; set; }

            public decimal? InitialQuantity { get; set; }
            public decimal? InitialUnitCost { get; set; }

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
            public string? PrimaryWarehouseName { get; set; }

            public int? MinStockLevel { get; set; }
            public int? MaxStockLevel { get; set; }
            public int? ReorderPoint { get; set; }
            public int? LeadTimeDays { get; set; }
            public decimal? UnitCost { get; set; }
            public decimal? RetailPrice { get; set; }

            public bool IsActive { get; set; }
            public bool IsObsolete { get; set; }
            public DateTime? ObsoleteDate { get; set; }
            public string? ReplacementCode { get; set; }

            public List<CatalogAttributeValueDto>? AttributeValues { get; set; }
            public string? PrimaryImageUrl { get; set; }
        }

        public class CatalogListDto : BaseDto
        {
            public string? OwnerOrgUnitName { get; set; }
            public string? PrimaryWarehouseName { get; set; }
            public string Code { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public CatalogType Type { get; set; }
            public string? TypeName { get; set; }
            public string? CategoryName { get; set; }
            public CirculationMode CirculationMode { get; set; }
            public string? CirculationModeName { get; set; }
            public bool IsActive { get; set; }
            public decimal? UnitCost { get; set; }
            public string? PrimaryImageUrl { get; set; }
        }

        public class CatalogCreateDto
        {
            public CatalogType Type { get; set; } = CatalogType.Materials;

            [Required]
            public string Code { get; set; } = string.Empty;

            [Required]
            public string Title { get; set; } = string.Empty;

            public string? Description { get; set; }
            public string? AlternateCodes { get; set; }

            public int CategoryId { get; set; }
            public int? SubCategoryId { get; set; }
            public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;

            public int OwnerOrgUnitId { get; set; }
            public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
            public decimal? InitialQuantity { get; set; }
            public decimal? InitialUnitCost { get; set; }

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
        }

        public class CatalogUpdateDto
        {
            [Required]
            public string Title { get; set; } = string.Empty;

            public string? Description { get; set; }
            public string? AlternateCodes { get; set; }

            public int CategoryId { get; set; }
            public int? SubCategoryId { get; set; }
            public CirculationMode CirculationMode { get; set; }

            public VisibilityLevel Visibility { get; set; }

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
            public decimal? InitialQuantity { get; set; }
            public decimal? InitialUnitCost { get; set; }
            public int? MinStockLevel { get; set; }
            public int? MaxStockLevel { get; set; }
            public int? ReorderPoint { get; set; }
            public int? LeadTimeDays { get; set; }
            public decimal? UnitCost { get; set; }
            public decimal? RetailPrice { get; set; }

            public bool IsActive { get; set; }
            public bool IsObsolete { get; set; }
            public string? ReplacementCode { get; set; }
        }


}