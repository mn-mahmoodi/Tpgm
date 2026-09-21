
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    /// <summary>
    /// گزارش عملیاتی روزانه (ثبت توسط مهندس شیفت در انتهای هر شیفت)
    /// </summary>
    public class OperationReportEntity : BaseEntity
    {
        /// <summary>
        /// شیفت عملیاتی (A, B, C, D, E)
        /// </summary>
        public int ShiftId { get; set; }

        /// <summary>
        /// نوع شیفت (روزکار، عصرکار، شب کار)
        /// </summary>
        public int? ShiftTypeId { get; set; }

        /// <summary>
        /// مهندس شیفت (کاربر مسئول)
        /// </summary>
        [ForeignKey(nameof(ShiftEngineerId))]
        public int ShiftEngineerId { get; set; }

        /// <summary>
        /// تاریخ و زمان ثبت گزارش (معمولاً پایان شیفت)
        /// </summary>
        public DateTime ReportDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// متن کامل گزارش کار انجام‌شده در این شیفت
        /// </summary>
        public string WorkReport { get; set; } = string.Empty;

        /// <summary>
        /// توضیحات برای شیفت بعدی (توصیه‌ها، هشدارها، موارد خاص)
        /// </summary>
        public string NextShiftRemarks { get; set; } = string.Empty;

        /// <summary>
        /// خلاصه وضعیت کلی (اختیاری)
        /// </summary>
        public string? Summary { get; set; }

        /// <summary>
        /// تعداد غذای مصرفی شیفت
        /// </summary>
        public int? MealCount { get; set; }

        /// <summary>
        /// تماس‌های تلفنی خارج از ساعت اداری
        /// </summary>
        public string? OutsideCalls { get; set; }

        /// <summary>
        /// وضعیت تأیید (برای مدیر بهره‌برداری)
        /// </summary>
        public bool IsApproved { get; set; } = false;

        /// <summary>
        /// تاریخ تأیید
        /// </summary>
        public DateTime? ApprovedDate { get; set; }

        /// <summary>
        /// تأییدکننده (مدیر بهره‌برداری)
        /// </summary>
        public int? ApprovedById { get; set; }

        // ===== روابط =====
        public virtual SystemEnumEntity ShiftType { get; set; } = null!;
        [ForeignKey("ShiftId")]
        public virtual SystemEnumEntity Shift { get; set; } = null!;
        [ForeignKey("ShiftEngineerId")]
        public virtual UserEntity ShiftEngineer { get; set; } = null!;
        public virtual UserEntity? ApprovedBy { get; set; }

        /// <summary>
        /// آیتم‌های گزارش مربوط به هر واحد تولیدی
        /// </summary>
        public virtual ICollection<OperationReportItemEntity> ReportItems { get; set; } = new List<OperationReportItemEntity>();

        /// <summary>
        /// وضعیت تجهیزات مستقل از واحد (global) – از طریق EquipmentStatusEntity با OperationReportItemId = null
        /// </summary>
        public virtual ICollection<EquipmentStatusEntity> GlobalEquipmentStatuses { get; set; } = new List<EquipmentStatusEntity>();

        /// <summary>
        /// بازدیدهای مستقل از واحد (global) – از طریق OperationVisitEntity با OperationReportItemId = null
        /// </summary>
        public virtual ICollection<OperationVisitEntity> GlobalOperationVisits { get; set; } = new List<OperationVisitEntity>();

        /// <summary>
        /// پیوست‌های گزارش (از جدول عمومی AttachmentEntity)
        /// </summary>
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();

        // ===== فیلدهای پویا =====
        public virtual ICollection<ReportFieldValueEntity> DynamicFieldValues { get; set; } = new List<ReportFieldValueEntity>();
        public virtual ICollection<ReportActivityResultEntity> DynamicActivities { get; set; } = new List<ReportActivityResultEntity>();
    }

}
