using Core.Entities.ActivityReport;
using Core.Entities.Asset;
using Core.Enums;

namespace Core.Entities
{
    public class MaintenanceActivityResultEntity : BaseEntity
    {
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }

        public int? AssetStatusHistoryId { get; set; }
        public AssetStatus? PreviousStatusValue { get; set; }
        public AssetStatus? NewStatusValue { get; set; }

        public MaintenanceSourceType SourceType { get; set; } = MaintenanceSourceType.ManualEntry;
        public int? SourceId { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }

        public MaintenanceResultStatus ResultStatus { get; set; } = MaintenanceResultStatus.Success;

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }

        public int? PerformedById { get; set; }
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedAt { get; set; }

        public decimal? TotalCost { get; set; }
        public int? FailureModeId { get; set; }

        // روابط
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual AssetStatusHistoryEntity? AssetStatusHistory { get; set; }
        public virtual UserEntity? PerformedBy { get; set; }
        public virtual UserEntity? VerifiedBy { get; set; }

        public virtual ICollection<MaintenancePartUsageEntity> PartUsages { get; set; } = new List<MaintenancePartUsageEntity>();
        public virtual ICollection<MaintenancePersonnelUsageEntity> PersonnelUsages { get; set; } = new List<MaintenancePersonnelUsageEntity>();
        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; } = new List<MaintenanceChecklistResultEntity>();
    }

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
        Deferred = 1746
    }

}