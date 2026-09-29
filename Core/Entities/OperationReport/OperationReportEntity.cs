using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.OperationReport
{
    /// <summary>
    /// گزارش عملیاتی روزانه
    /// </summary>
    public class OperationReportEntity : BaseEntity
    {
        // ===== نوع گزارش =====
        /// <summary>
        /// نوع گزارش (FK به OperationReportTypeEntity)
        /// </summary>
        public int? ReportTypeId { get; set; }

        /// <summary>
        /// بخش مرتبط (SystemEnumTypes.HotelDepartment)
        /// </summary>
        public int? DepartmentId { get; set; }

        // ===== اطلاعات شیفت =====
        public int ShiftId { get; set; }
        public int? ShiftTypeId { get; set; }

        [ForeignKey(nameof(ShiftEngineerId))]
        public int ShiftEngineerId { get; set; }

        public DateTime ReportDate { get; set; } = DateTime.UtcNow;
        public string WorkReport { get; set; } = string.Empty;
        public string NextShiftRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }

        // ⚠️ MealCount و OutsideCalls حذف شدند (به AttributeValue منتقل شدند)

        // ===== وضعیت تأیید =====
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }

        // ===== روابط =====
        public virtual OperationReportTypeEntity? ReportType { get; set; }
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual SystemEnumEntity ShiftType { get; set; } = null!;
        [ForeignKey("ShiftId")]
        public virtual SystemEnumEntity Shift { get; set; } = null!;
        [ForeignKey("ShiftEngineerId")]
        public virtual UserEntity ShiftEngineer { get; set; } = null!;
        public virtual UserEntity? ApprovedBy { get; set; }

        /// <summary>
        /// آیتم‌های گزارش (یک رکورد برای هر واحد/بخش)
        /// </summary>
        public virtual ICollection<OperationReportItemEntity> ReportItems { get; set; }
            = new List<OperationReportItemEntity>();

        /// <summary>
        /// مقادیر فیلدهای پویا (سطح گزارش)
        /// </summary>
        public virtual ICollection<OperationReportAttributeValueEntity> AttributeValues { get; set; }
            = new List<OperationReportAttributeValueEntity>();

        /// <summary>
        /// نتایج فعالیت‌ها (سطح گزارش - شامل بازدیدها)
        /// </summary>
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        /// <summary>
        /// تغییرات وضعیت دارایی‌ها
        /// </summary>
        public virtual ICollection<AssetStatusEntity> AssetStatuses { get; set; }
            = new List<AssetStatusEntity>();

        /// <summary>
        /// پیوست‌های گزارش
        /// </summary>
        public virtual ICollection<AttachmentEntity> Attachments { get; set; }
            = new List<AttachmentEntity>();
    }
}
