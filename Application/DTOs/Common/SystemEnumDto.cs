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

    /// <summary>
    /// DTO درختی SystemEnum برای نمایش سلسله‌مراتبی (بدون محدودیت عمق)
    /// </summary>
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

    /// <summary>
    /// DTO تک‌رکوردی SystemEnum (بدون زیرمجموعه)
    /// </summary>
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

    /// <summary>
    /// DTO ایجاد SystemEnum؛ Id اختیاری است و در صورت ارسال، با IDENTITY_INSERT درج می‌شود
    /// </summary>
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

    /// <summary>
    /// DTO ویرایش SystemEnum؛ Id اجباری و غیرقابل تغییر است
    /// </summary>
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
