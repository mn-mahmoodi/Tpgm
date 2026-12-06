using Core.Entities.Asset;
using Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.ActivityReport
{
    public class ActivityReportEntity : BaseEntity, IShareable
    {
        public int ReportTypeId { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Organization;
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }

        public ShiftType? ShiftType { get; set; }
        public DateTime ReportDate { get; set; } = DateTime.UtcNow;

        public string WorkReport { get; set; } = string.Empty;          // گزارش کار انجام‌شده
        public string NextReportRemarks { get; set; } = string.Empty;   // توضیحات برای شیفت بعد
        public string? Summary { get; set; }

        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }

        // روابط
        public virtual ActivityReportTypeEntity? ReportType { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; } = new List<ActivityReportAttributeValueEntity>();
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; } = new List<MaintenanceActivityResultEntity>();
        public virtual ICollection<AssetStatusHistoryEntity> AssetStatusHistories { get; set; } = new List<AssetStatusHistoryEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }

    public enum ShiftType : short
    {
        [EnumMeta("روزکار")]
        DayShift = 1660,

        [EnumMeta("عصرکار")]
        AfternoonShift = 1661,

        [EnumMeta("شب‌کار")]
        NightShift = 1662
    }
}
