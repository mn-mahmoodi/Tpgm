using System.ComponentModel.DataAnnotations;

namespace Core.Entities.OperationReport
{
    /// <summary>
    /// نوع گزارش - برای تفکیک گزارش‌ها بین واحدهای مختلف سازمان
    /// </summary>
    public class OperationReportTypeEntity : BaseEntity
    {
        /// <summary>
        /// کلید یکتا (مثلاً "OperationDaily", "HousekeepingDaily")
        /// </summary>
        [Required, MaxLength(100)]
        public string TypeKey { get; set; } = string.Empty;

        /// <summary>
        /// عنوان نمایشی
        /// </summary>
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        /// <summary>
        /// بخش مرتبط (اختیاری) - SystemEnumTypes.HotelDepartment
        /// </summary>
        public int? DepartmentId { get; set; }

        /// <summary>
        /// آیا این گزارش نیاز به تأیید دارد؟
        /// </summary>
        public bool RequiresApproval { get; set; } = true;

        /// <summary>
        /// ارجاع به SystemClaimEntity برای کنترل دسترسی
        /// کاربران فقط گزارش‌هایی را می‌بینند که مجوز آن را دارند
        /// </summary>
        public int? PermissionId { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        // ===== روابط =====
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual SystemClaimEntity? Permission { get; set; }

        /// <summary>
        /// گزارش‌های این نوع
        /// </summary>
        public virtual ICollection<OperationReportEntity> Reports { get; set; }
            = new List<OperationReportEntity>();

        /// <summary>
        /// انتساب‌های Attribute به این نوع گزارش (چند-به-چند از طریق OperationReportAttributeAssignments)
        /// </summary>
        public virtual ICollection<OperationReportAttributeAssignmentEntity> AttributeAssignments { get; set; }
            = new List<OperationReportAttributeAssignmentEntity>();
    }
}
