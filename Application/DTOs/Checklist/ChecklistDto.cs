namespace Application.DTOs.Checklist
{
    /// <summary>
    /// DTO کامل برای چک‌لیست
    /// </summary>
    public class ChecklistDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }
        public List<ChecklistItemDto> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }

    /// <summary>
    /// DTO سبک برای لیست چک‌لیست‌ها
    /// </summary>
    public class ChecklistListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد چک‌لیست
    /// </summary>
    public class ChecklistCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public int? MaintenanceActivityId { get; set; }
        public List<ChecklistItemCreateDto>? Items { get; set; }
    }

    /// <summary>
    /// DTO برای بروزرسانی چک‌لیست
    /// </summary>
    public class ChecklistUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int? MaintenanceActivityId { get; set; }
    }

    /// <summary>
    /// DTO برای آیتم‌های چک‌لیست
    /// </summary>
    public class ChecklistItemDto
    {
        public int Id { get; set; }
        public int ChecklistId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; }
        public bool IsCompleted { get; set; }
        public string? CompletionNote { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? CompletedById { get; set; }
        public string? CompletedByName { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد آیتم چک‌لیست
    /// </summary>
    public class ChecklistItemCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; } = false;
    }

    /// <summary>
    /// DTO برای بروزرسانی آیتم چک‌لیست
    /// </summary>
    public class ChecklistItemUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; }
        public bool IsCompleted { get; set; }
        public string? CompletionNote { get; set; }
    }
}
