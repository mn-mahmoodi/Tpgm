// Application/DTOs/Catalog/CatalogListDto.cs
using Application.DTOs.Common;
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    /// <summary>DTO سبک برای لیست — بدون ExtendedMetadata و AttributeValues</summary>
    public class CatalogListDto : BaseDto<int>
    {
        public CatalogType Type { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }

        public VisibilityLevel Visibility { get; set; }
        public int OwnerOrgUnitId { get; set; }
        public string? OwnerOrgUnitName { get; set; }

        public CirculationMode CirculationMode { get; set; }

        public bool IsActive { get; set; }
        public bool IsObsolete { get; set; }

        public int? PrimaryWarehouseId { get; set; }
        public string? PrimaryWarehouseName { get; set; }

        public decimal? UnitCost { get; set; }
        public decimal? RetailPrice { get; set; }

        public string? PrimaryImageUrl { get; set; }
    }
}