namespace Application.DTOs.Maintenance
{
    /// <summary>
    /// DTO کامل برای فعالیت نگهداری
    /// </summary>
    public class MaintenanceActivityDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short ActivityTypeCode { get; set; }
        public string? ActivityTypeLabel { get; set; }
        public int? AssetId { get; set; }
        public string? AssetTitle { get; set; }
        public string? AssetCode { get; set; }
        public bool IsActive { get; set; }
        public bool IsPreventive { get; set; }
        public int? FrequencyDays { get; set; }
        public DateTime? LastExecutionDate { get; set; }
        public DateTime? NextExecutionDate { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public string? Instructions { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
    }

    /// <summary>
    /// DTO سبک برای لیست فعالیت‌های نگهداری
    /// </summary>
    public class MaintenanceActivityListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public short ActivityTypeCode { get; set; }
        public string? ActivityTypeLabel { get; set; }
        public int? AssetId { get; set; }
        public string? AssetTitle { get; set; }
        public bool IsActive { get; set; }
        public bool IsPreventive { get; set; }
        public DateTime? NextExecutionDate { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد فعالیت نگهداری
    /// </summary>
    public class MaintenanceActivityCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short ActivityTypeCode { get; set; }
        public int? AssetId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPreventive { get; set; }
        public int? FrequencyDays { get; set; }
        public DateTime? NextExecutionDate { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public string? Instructions { get; set; }
    }

    /// <summary>
    /// DTO برای بروزرسانی فعالیت نگهداری
    /// </summary>
    public class MaintenanceActivityUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short ActivityTypeCode { get; set; }
        public int? AssetId { get; set; }
        public bool IsActive { get; set; }
        public bool IsPreventive { get; set; }
        public int? FrequencyDays { get; set; }
        public DateTime? NextExecutionDate { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public string? Instructions { get; set; }
    }
}
