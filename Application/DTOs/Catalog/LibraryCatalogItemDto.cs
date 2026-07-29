using Application.DTOs.Common;
using Core.Enums;

namespace Application.DTOs.Catalog
{
    /// <summary>
    /// DTO for library catalog items (books, documents, periodicals, etc.)
    /// </summary>
    public class LibraryCatalogItemDto : BaseDto<int>
    {
        // Catalog Type - always Library
        public CatalogType Type { get; set; } = CatalogType.Library;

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

        // Library/Document Properties
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public string? ISBN { get; set; }
        public string? ISSN { get; set; }
        public string? DOI { get; set; }
        public string? Language { get; set; }
        public string? Edition { get; set; }
        public int? PageCount { get; set; }
        public string? Subject { get; set; }
        public string? Keywords { get; set; }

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

