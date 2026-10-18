using Core.Entities.ActivityReport;
using Core.Entities.Asset;

namespace Core.Entities
{
    /// <summary>
    /// نتیجه نهایی یک فعالیت نگهداری
    /// از سه منبع می‌تواند ایجاد شود: Report, WorkOrder, DirectEntry
    /// </summary>
    public class MaintenanceActivityResultEntity : BaseEntity
    {
        // ===== ارجاع به فعالیت اصلی =====
        public int? MaintenanceActivityId { get; set; }

        // ===== دارایی هدف (Nullable) =====
        /// <summary>
        /// شناسه دارایی (می‌تواند Null باشد)
        /// </summary>
        public int? AssetId { get; set; }

        // ===== تغییر وضعیت دارایی ناشی از فعالیت (اختیاری) =====
        /// <summary>
        /// اگر این فعالیت منجر به تغییر وضعیت دارایی شده باشد، شناسه رکورد AssetStatus مربوطه.
        /// </summary>
        public int? ResultingAssetStatusId { get; set; }

        /// <summary>
        /// وضعیت دارایی قبل از انجام این فعالیت (برای ردیابی تغییر).
        /// </summary>
        public int? PreviousAssetStatusId { get; set; }

        /// <summary>
        /// وضعیت دارایی بعد از انجام این فعالیت (برای ردیابی تغییر).
        /// </summary>
        public int? NewAssetStatusId { get; set; }

        // ===== منبع ثبت نتیجه =====
        /// <summary>
        /// نوع منبع: 
        /// 1 = ReportActivity (فعالیت نگهداری از گزارش)
        /// 2 = ReportInspection (بازدید از گزارش)
        /// 3 = WorkOrderTask (از تسک دستور کار)
        /// 4 = DirectEntry (ثبت مستقیم)
        /// </summary>
        public int SourceTypeId { get; set; }

        /// <summary>
        /// شناسه منبع (ReportActivityResultId یا WorkOrderTaskId یا Null)
        /// </summary>
        public int? SourceId { get; set; }

        /// <summary>
        /// ارجاع به Attribute تعریف‌شده در گزارش (اختیاری)
        /// اگر این نتیجه از یک ActivityReportAttribute آمده باشد
        /// </summary>
        public int? AttributeId { get; set; }

        // ===== اطلاعات اجرا =====
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }

        // ===== نتیجه =====
        /// <summary>
        /// 1=Success, 2=Failed, 3=PartiallyCompleted, 4=Pending, 5=Cancelled, 6=Deferred
        /// </summary>
        public int ResultStatusId { get; set; }

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }

        // ===== مجری و تأییدکننده =====
        public int? PerformedById { get; set; }
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedAt { get; set; }

        // ===== هزینه =====
        public decimal? TotalCost { get; set; }

        // ===== روابط =====
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual AssetStatusEntity? ResultingAssetStatus { get; set; }
        public virtual SystemEnumEntity? PreviousAssetStatus { get; set; }
        public virtual SystemEnumEntity? NewAssetStatus { get; set; }
        /// <summary>
        /// Navigation به Attribute
        /// </summary>
        public virtual ActivityReportAttributeEntity? Attribute { get; set; }
        public virtual SystemEnumEntity SourceType { get; set; } = null!;
        public virtual SystemEnumEntity ResultStatus { get; set; } = null!;
        public virtual UserEntity? PerformedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }

        // ===== مصرف قطعات و پرسنل (Polymorphic) =====
        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
            = new List<MaintenancePartUsageEntity>();
        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
            = new List<MaintenancePersonnelUsageEntity>();

        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }
}
