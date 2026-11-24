// Application/DTOs/Catalog/CatalogDto.cs
using Application.DTOs.Common;
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    /// <summary>DTO کامل — برای نمایش جزئیات</summary>
    public class CatalogDto : BaseDto<int>
    {
        public CatalogType Type { get; set; } = CatalogType.Materials;
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AlternateCodes { get; set; }

        // مالکیت و دید (IShareable)
        public int OwnerOrgUnitId { get; set; }
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        public CirculationMode CirculationMode { get; set; } = CirculationMode.Consumable;

        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        // مشخصات عمومی
        public decimal? Weight { get; set; }
        public decimal? Volume { get; set; }
        public string? Dimensions { get; set; }
        public string? Color { get; set; }
        public string? Material { get; set; }

        // کنترل موجودی
        public bool TrackIndividualUnits { get; set; }
        public bool TrackSerialNumbers { get; set; }
        public bool TrackBatchNumbers { get; set; }
        public bool TrackExpiryDates { get; set; }

        // مدیریت انبار
        public int? PrimaryWarehouseId { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReorderPoint { get; set; }
        public int? LeadTimeDays { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        // وضعیت
        public bool IsActive { get; set; } = true;
        public bool IsObsolete { get; set; }
        public DateTime? ObsoleteDate { get; set; }
        public string? ReplacementCode { get; set; }
        public bool IsSystemDefault { get; set; }

        public string? ExtendedMetadataJson { get; set; }

        // ===== Read-only projections =====
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public string? OwnerOrgUnitName { get; set; }
        public string? PrimaryWarehouseName { get; set; }
        public string? PrimaryImageUrl { get; set; }

        public List<CatalogAttributeValueDto>? AttributeValues { get; set; }
    }

}