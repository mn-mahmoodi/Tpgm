using Core.Entities.ActivityReport;
using Core.Entities.Asset;

namespace Core.Entities
{
    /// <summary>
    /// نتیجه نهایی یک فعالیت نگهداری.
    /// منبع حقیقت برای «چه اتفاقی افتاد».
    /// DurationMinutes و TotalCost در SaveChanges/Interceptor محاسبه می‌شوند.
    /// </summary>
    public class MaintenanceActivityResultEntity : BaseEntity
    {
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }

        // ===== تغییر وضعیت دارایی ناشی از فعالیت =====
        /// <summary>ارجاع به رکورد AssetStatusHistory (نه مقدار enum).</summary>
        public int? AssetStatusHistoryId { get; set; }

        /// <summary>SystemEnumTypes.AssetStatus.</summary>
        public int? PreviousStatusValueId { get; set; }

        /// <summary>SystemEnumTypes.AssetStatus.</summary>
        public int? NewStatusValueId { get; set; }

        // ===== منبع ثبت نتیجه =====
        /// <summary>SystemEnumTypes.MaintenanceResultSource:
        /// 1=ReportActivity, 2=ReportInspection, 3=WorkOrderTask, 4=DirectEntry</summary>
        public int SourceTypeId { get; set; }

        public int? SourceId { get; set; }
        public int? AttributeId { get; set; }

        // ===== اطلاعات اجرا =====
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        /// <summary>محاسبه‌شده در SaveChanges از StartTime/EndTime.</summary>
        public int? DurationMinutes { get; set; }

        // ===== نتیجه =====
        /// <summary>SystemEnumTypes.MaintenanceResultStatus:
        /// 1=Success, 2=Failed, 3=PartiallyCompleted, 4=Pending, 5=Cancelled, 6=Deferred</summary>
        public int ResultStatusId { get; set; }

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }

        // ===== مجری و تأییدکننده =====
        public int? PerformedById { get; set; }
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedAt { get; set; }

        // ===== هزینه (denormalized از PartUsages + PersonnelUsages) =====
        public decimal? TotalCost { get; set; }

        // ===== خرابی (برای RCA — در فاز بعد به MaintenanceFailureMode متصل می‌شود) =====
        public int? FailureModeId { get; set; }

        // ===== روابط =====
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual AssetStatusHistoryEntity? AssetStatusHistory { get; set; }
        public virtual SystemEnumEntity? PreviousStatusValue { get; set; }
        public virtual SystemEnumEntity? NewStatusValue { get; set; }
        public virtual ActivityReportAttributeEntity? Attribute { get; set; }
        public virtual SystemEnumEntity SourceType { get; set; } = null!;
        public virtual SystemEnumEntity ResultStatus { get; set; } = null!;
        public virtual UserEntity? PerformedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }

        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
            = new List<MaintenancePartUsageEntity>();

        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
            = new List<MaintenancePersonnelUsageEntity>();

        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }
}