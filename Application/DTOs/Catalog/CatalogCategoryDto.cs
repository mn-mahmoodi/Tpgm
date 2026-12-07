using Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Catalog
{
    // ===================== CatalogCategory =====================
    public class CatalogCategoryDto : BaseDto
    {
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }

        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

        public List<CatalogCategoryDto>? Children { get; set; }
    }

    public class CatalogCategoryListDto : BaseDto
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? ParentName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class CatalogCategoryCreateDto
    {
        public int? ParentId { get; set; }
        public int Code { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }

}

