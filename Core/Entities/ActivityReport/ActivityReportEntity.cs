using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.ActivityReport
{
    /// <summary>
    /// گزارش عملیاتی روزانه
    /// </summary>
    public class ActivityReportEntity : BaseEntity, IOwnedByUnit
    {
        // ===== نوع گزارش =====
        /// <summary>
        /// نوع گزارش (FK به ActivityReportTypeEntity)
        /// </summary>
        public int? ReportTypeId { get; set; }

        /// <summary>
        /// بخش مرتبط (SystemEnumTypes.HotelDepartment)
        /// </summary>
        public int? DepartmentId { get; set; }

        // ===== مالکیت (IOwnedByUnit) =====
        /// <summary>واحد مالک سند؛ پیش‌فرض: واحد اصلی کاربر ثبت‌کننده. دید سند از همین واحد می‌آید.</summary>
        public int? OwnerOrgUnitId { get; set; }

        // ===== اطلاعات شیفت =====
        public OperationShift Shift { get; set; } = OperationShift.A;   // ⭐ enum (OperationShift) — smallint؛ جایگزین ShiftId + navigation
        public ShiftType? ShiftType { get; set; }   // ⭐ enum (ShiftType) — smallint؛ جایگزین ShiftTypeId + navigation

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
        public virtual ActivityReportTypeEntity? ReportType { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual SystemEnumEntity? Department { get; set; }
        [ForeignKey("ShiftEngineerId")]
        public virtual UserEntity ShiftEngineer { get; set; } = null!;
        public virtual UserEntity? ApprovedBy { get; set; }

        /// <summary>
        /// آیتم‌های گزارش (یک رکورد برای هر واحد/بخش)
        /// </summary>
        public virtual ICollection<ActivityReportItemEntity> ReportItems { get; set; }
            = new List<ActivityReportItemEntity>();

        /// <summary>
        /// مقادیر فیلدهای پویا (سطح گزارش)
        /// </summary>
        public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; }
            = new List<ActivityReportAttributeValueEntity>();

        /// <summary>
        /// نتایج فعالیت‌ها (سطح گزارش - شامل بازدیدها)
        /// </summary>
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        /// <summary>
        /// تغییرات وضعیت دارایی‌ها
        /// </summary>
        public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
            = new List<AssetStatusHistoryEntity>();

        /// <summary>
        /// پیوست‌های گزارش
        /// </summary>
        public virtual ICollection<AttachmentEntity> Attachments { get; set; }
            = new List<AttachmentEntity>();
    }

    /// <summary>نوع شیفت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «ShiftType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("ShiftType", Title = "نوع شیفت", Description = "روزکار، عصرکار و شب کار")]
    public enum ShiftType : short
    {
        [EnumMeta("روزکار")]
        DayShift = 1,
        [EnumMeta("عصرکار")]
        AfternoonShift = 2,
        [EnumMeta("شب کار")]
        NightShift = 3,
    }

    /// <summary>نوع شیفت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «OperationShift»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("OperationShift", Title = "نوع شیفت", Description = "A, B, C, D, E")]
    public enum OperationShift : short
    {
        [EnumMeta("شیفت A", Description = "شیفت A")]
        A = 480,
        [EnumMeta("شیفت B", Description = "شیفت B")]
        B = 481,
        [EnumMeta("شیفت C", Description = "شیفت C")]
        C = 482,
        [EnumMeta("شیفت D", Description = "شیفت D")]
        D = 483,
        [EnumMeta("شیفت E", Description = "شیفت E")]
        E = 484,
    }

}
