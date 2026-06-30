namespace Application.DTOs.Warehouse
{
    public class WarehouseCatalogCategoryDto : BaseDto<int>
    {
        public int? ParentId { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Library-specific
        public string? DeweyRangeStart { get; set; }
        public string? DeweyRangeEnd { get; set; }
        public string? LibraryOfCongressCode { get; set; }
        
        // Navigation (for response only)
        public string? ParentName { get; set; }
        public List<WarehouseCatalogCategoryDto>? Children { get; set; }
    }
}

