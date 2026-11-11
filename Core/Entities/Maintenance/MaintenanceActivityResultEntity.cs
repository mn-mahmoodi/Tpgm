using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;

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
        public AssetStatus? PreviousStatusValue { get; set; }   // ⭐ enum (AssetStatus) — smallint؛ جایگزین PreviousStatusValueId + navigation

        /// <summary>SystemEnumTypes.AssetStatus.</summary>
        public AssetStatus? NewStatusValue { get; set; }   // ⭐ enum (AssetStatus) — smallint؛ جایگزین NewStatusValueId + navigation

        // ===== منبع ثبت نتیجه =====
        /// <summary>SystemEnumTypes.MaintenanceResultSource:
        /// 1=ReportActivity, 2=ReportInspection, 3=WorkOrderTask, 4=DirectEntry</summary>
        public MaintenanceResultSourceType SourceType { get; set; } = MaintenanceResultSourceType.ReportActivity;   // ⭐ enum (MaintenanceResultSourceType) — smallint؛ جایگزین SourceTypeId + navigation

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
        public MaintenanceResultStatus ResultStatus { get; set; } = MaintenanceResultStatus.Success;   // ⭐ enum (MaintenanceResultStatus) — smallint؛ جایگزین ResultStatusId + navigation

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
        public virtual ActivityReportAttributeEntity? Attribute { get; set; }
        public virtual UserEntity? PerformedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }

        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; }
            = new List<MaintenancePartUsageEntity>();

        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; }
            = new List<MaintenancePersonnelUsageEntity>();

        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }

    /// <summary>وضعیت نتیجه فعالیت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceResultStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceResultStatus", Title = "وضعیت نتیجه فعالیت")]
    public enum MaintenanceResultStatus : short
    {
        [EnumMeta("موفق", Color = "#28a745")]
        Success = 1741,
        [EnumMeta("ناموفق", Color = "#dc3545")]
        Failed = 1742,
        [EnumMeta("نیمه‌کاره", Color = "#fd7e14")]
        PartiallyCompleted = 1743,
        [EnumMeta("در انتظار بررسی", Color = "#ffc107")]
        Pending = 1744,
        [EnumMeta("لغو شده", Color = "#6c757d")]
        Cancelled = 1745,
        [EnumMeta("به تعویق افتاده", Color = "#8b5cf6")]
        Deferred = 1746,
    }

    /// <summary>نوع منبع نتیجه فعالیت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceResultSourceType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceResultSourceType", Title = "نوع منبع نتیجه فعالیت")]
    public enum MaintenanceResultSourceType : short
    {
        [EnumMeta("از گزارش بهره‌برداری (فعالیت)")]
        ReportActivity = 1731,
        [EnumMeta("از گزارش بهره‌برداری (بازدید)")]
        ReportInspection = 1732,
        [EnumMeta("از تسک دستور کار")]
        WorkOrderTask = 1733,
        [EnumMeta("ثبت مستقیم")]
        DirectEntry = 1734,
    }

}