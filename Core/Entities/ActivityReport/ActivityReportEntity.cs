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
        public ShiftType? ShiftType { get; set; }   
        public DateTime ReportDate { get; set; } = DateTime.UtcNow;
        public string WorkReport { get; set; } = string.Empty;
        public string NextReportRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        // ===== وضعیت تأیید =====
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? VisibilityChangedDate { get; set; }
        public int? VisibilityChangedById { get; set; }


        // ===== روابط =====
        public virtual ActivityReportTypeEntity? ReportType { get; set; }
        public virtual OrganizationUnitEntity? OwnerOrgUnit { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual UserEntity? VisibilityChangedBy { get; set; }

        public virtual ICollection<ActivityReportAttributeValueEntity> AttributeValues { get; set; } = new List<ActivityReportAttributeValueEntity>();
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; } = new List<MaintenanceActivityResultEntity>();
        public virtual ICollection<AssetStatusHistoryEntity> AssetStatusHistories { get; set; } = new List<AssetStatusHistoryEntity>();
        public virtual ICollection<AttachmentEntity> Attachments { get; set; } = new List<AttachmentEntity>();
    }

    /// <summary>نوع شیفت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «ShiftType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("ShiftType", Title = "نوع شیفت", Description = "روزکار، عصرکار و شب کار")]
    public enum ShiftType : short
    {
        [EnumMeta("روزکار")]
        DayShift = 1660,
        [EnumMeta("عصرکار")]
        AfternoonShift = 1661,
        [EnumMeta("شب کار")]
        NightShift = 1662
    }
}
