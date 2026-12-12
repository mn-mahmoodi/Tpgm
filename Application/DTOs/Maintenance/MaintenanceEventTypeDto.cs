namespace Application.DTOs.Maintenance
{
    /// <summary>
    /// DTO کامل برای نوع رویداد نگهداری
    /// </summary>
    public class MaintenanceEventTypeDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short MaintenanceTypeCode { get; set; }
        public string? MaintenanceTypeLabel { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }

    /// <summary>
    /// DTO سبک برای لیست انواع رویداد نگهداری
    /// </summary>
    public class MaintenanceEventTypeListDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public short MaintenanceTypeCode { get; set; }
        public string? MaintenanceTypeLabel { get; set; }
        public bool IsActive { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد نوع رویداد نگهداری
    /// </summary>
    public class MaintenanceEventTypeCreateDto
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short MaintenanceTypeCode { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }

    /// <summary>
    /// DTO برای بروزرسانی نوع رویداد نگهداری
    /// </summary>
    public class MaintenanceEventTypeUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short MaintenanceTypeCode { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }
}
