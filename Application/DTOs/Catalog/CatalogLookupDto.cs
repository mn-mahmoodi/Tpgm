// Application/DTOs/Catalog/CatalogLookupDto.cs
using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    /// <summary>
    /// DTO سبک برای انتخابگرها (picker/autocomplete).
    /// فقط فیلدهای لازم برای نمایش و شناسایی — بدون metadata و attributeها.
    /// </summary>
    public class CatalogLookupDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public CatalogType Type { get; set; }
        public CirculationMode CirculationMode { get; set; }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public string? PrimaryImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}
