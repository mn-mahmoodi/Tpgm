namespace Application.DTOs.Common
{
    public class SystemEnumDto
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystem { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string? BadgeColor { get; set; }
        public string? Metadata { get; set; }
        public string? LocalizationKey { get; set; }
        public List<SystemEnumDto>? Children { get; set; }
    }

    public class SystemEnumTreeDto
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystem { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string? BadgeColor { get; set; }
        public string? Metadata { get; set; }
        public string? LocalizationKey { get; set; }
        public List<SystemEnumTreeDto> Children { get; set; } = new();
    }

    public class SystemEnumDetailDto
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystem { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string? BadgeColor { get; set; }
        public string? Metadata { get; set; }
        public string? LocalizationKey { get; set; }
    }

    public class CreateSystemEnumDto
    {
        public int? Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsSystem { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string? BadgeColor { get; set; }
        public string? Metadata { get; set; }
        public string? LocalizationKey { get; set; }
    }

    public class UpdateSystemEnumDto
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsSystem { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string? BadgeColor { get; set; }
        public string? Metadata { get; set; }
        public string? LocalizationKey { get; set; }
    }
}
