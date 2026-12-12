namespace Application.DTOs.Common
{
    /// <summary>
    /// DTO کامل برای Enum‌های سیستمی
    /// </summary>
    public class SystemEnumDto
    {
        public int Id { get; set; }
        
        /// <summary>
        /// خانواده Enum (مثلاً AssetStatus, TicketPriority)
        /// </summary>
        public string Family { get; set; } = string.Empty;
        
        /// <summary>
        /// کد عددی Enum
        /// </summary>
        public short Code { get; set; }
        
        /// <summary>
        /// عنوان فارسی
        /// </summary>
        public string Label { get; set; } = string.Empty;
        
        /// <summary>
        /// توضیحات
        /// </summary>
        public string? Description { get; set; }
        
        /// <summary>
        /// ترتیب نمایش
        /// </summary>
        public int DisplayOrder { get; set; }
        
        /// <summary>
        /// آیا فعال است؟
        /// </summary>
        public bool IsActive { get; set; }
        
        /// <summary>
        /// رنگ نمایش (اختیاری، برای UI)
        /// </summary>
        public string? Color { get; set; }
        
        /// <summary>
        /// آیکون (اختیاری، برای UI)
        /// </summary>
        public string? Icon { get; set; }
        
        /// <summary>
        /// متادیتای اضافی (JSON)
        /// </summary>
        public string? Metadata { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
    }

    /// <summary>
    /// DTO سبک برای لیست Enum‌های سیستمی
    /// </summary>
    public class SystemEnumListDto
    {
        public int Id { get; set; }
        public string Family { get; set; } = string.Empty;
        public short Code { get; set; }
        public string Label { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
    }

    /// <summary>
    /// DTO برای ایجاد Enum سیستمی
    /// </summary>
    public class SystemEnumCreateDto
    {
        public string Family { get; set; } = string.Empty;
        public short Code { get; set; }
        public string Label { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Color { get; set; }
        public string? Icon { get; set; }
        public string? Metadata { get; set; }
    }

    /// <summary>
    /// DTO برای بروزرسانی Enum سیستمی
    /// </summary>
    public class SystemEnumUpdateDto
    {
        public string Label { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string? Color { get; set; }
        public string? Icon { get; set; }
        public string? Metadata { get; set; }
    }
}
