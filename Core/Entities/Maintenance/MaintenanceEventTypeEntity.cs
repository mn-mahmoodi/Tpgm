using System.ComponentModel.DataAnnotations;

namespace Core.Entities.Maintenance
{
    /// <summary>
    /// نوع رویداد/خرابی (Failure Mode) بر اساس ISO 14224.
    /// در فاز ۱ فقط دسته‌بندی پایه؛ اتصال کامل FailureMode در فاز ۲.
    /// </summary>
    public class MaintenanceEventTypeEntity : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        /// <summary>آیا این رویداد یک «خرابی» است یا صرفاً Condition؟</summary>
        public bool IsFailure { get; set; }

        /// <summary>SystemEnumTypes.FailureCategory (Mechanical/Electrical/Instrumentation/...).</summary>
        public int? FailureCategoryId { get; set; }

        /// <summary>SystemEnumTypes.Severity.</summary>
        public int? SeverityId { get; set; }

        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual SystemEnumEntity? FailureCategory { get; set; }
        public virtual SystemEnumEntity? Severity { get; set; }
    }
}