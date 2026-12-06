using Core.Enums;

namespace Core.Entities
{
    public class HSEClearanceEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }

        public HSEClearanceType ClearanceType { get; set; } = HSEClearanceType.HotWork;

        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public HSEClearanceStatus Status { get; set; } = HSEClearanceStatus.Requested;

        public string? Conditions { get; set; }

        public int? RequestedById { get; set; }
        public int? ApprovedById { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }

        public int? PermitRequirementId { get; set; }
        public int? IsolationCertificateId { get; set; }

        // تست گاز
        public bool GasTestCompleted { get; set; }
        public DateTime? GasTestDate { get; set; }
        public string? GasTestResults { get; set; }

        // SIMOPS
        public bool IsSIMOPSConflict { get; set; }
        public string? SIMOPSResolution { get; set; }

        // نفرات ویژه
        public int? FireWatchPersonId { get; set; }
        public int? StandbyPersonId { get; set; }

        public bool RescuePlanApproved { get; set; }

        // روابط
        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity? RequestedBy { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual UserEntity? FireWatchPerson { get; set; }
        public virtual UserEntity? StandbyPerson { get; set; }
        public virtual MaintenanceRequirementEntity? PermitRequirement { get; set; }
    }

    public enum HSEClearanceStatus : short
    {
        [EnumMeta("درخواست")]
        Requested = 580,

        [EnumMeta("تأیید")]
        Approved = 581,

        [EnumMeta("رد")]
        Rejected = 582,

        [EnumMeta("لغو")]
        Cancelled = 583,

        [EnumMeta("نیاز نیست")]
        NotRequired = 584
    }

}