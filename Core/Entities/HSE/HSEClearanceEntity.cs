using Core.Enums;

namespace Core.Entities
{
    public class HSEClearanceEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public HSEClearanceType ClearanceType { get; set; } = HSEClearanceType.HotWork;   // ⭐ enum (HSEClearanceType) — smallint؛ جایگزین ClearanceTypeId + navigation
        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public HSEClearanceStatus Status { get; set; } = HSEClearanceStatus.Requested;   // ⭐ enum (HSEClearanceStatus) — smallint؛ جایگزین StatusId + navigation
        public string? Conditions { get; set; }
        public int? RequestedById { get; set; }    // User
        public int? ApprovedById { get; set; }     // User
        public DateTime? ApprovedDate { get; set; }
        public string? Remarks { get; set; }

        // ===== ارتباط با نیازمندی پرمیت =====
        public int? PermitRequirementId { get; set; }

        // ===== ارتباط با گواهی ایزولاسیون =====
        public int? IsolationCertificateId { get; set; }

        // ===== تست گاز =====
        public bool GasTestCompleted { get; set; }
        public DateTime? GasTestDate { get; set; }
        public string? GasTestResults { get; set; }

        // ===== SIMOPS =====
        public bool IsSIMOPSConflict { get; set; }
        public string? SIMOPSResolution { get; set; }

        // ===== نفرات ویژه =====
        public int? FireWatchPersonId { get; set; }
        public int? StandbyPersonId { get; set; }

        // ===== طرح نجات =====
        public bool RescuePlanApproved { get; set; }

        public virtual WorkOrderEntity WorkOrder { get; set; } = null!;
        public virtual UserEntity? RequestedBy { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual UserEntity? FireWatchPerson { get; set; }
        public virtual UserEntity? StandbyPerson { get; set; }
        public virtual MaintenanceRequirementEntity? PermitRequirement { get; set; }
    }

    /// <summary>وضعیت مجوز HSE. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «HSEClearanceStatus»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("HSEClearanceStatus", Title = "وضعیت مجوز HSE", Description = "درخواست، تأیید، رد، لغو، نیاز نیست")]
    public enum HSEClearanceStatus : short
    {
        [EnumMeta("درخواست", Description = "درخواست مجوز ثبت شده")]
        Requested = 580,
        [EnumMeta("تأیید", Description = "مجوز صادر شده")]
        Approved = 581,
        [EnumMeta("رد", Description = "مجوز رد شده")]
        Rejected = 582,
        [EnumMeta("لغو", Description = "مجوز لغو شده")]
        Cancelled = 583,
        [EnumMeta("نیاز نیست", Description = "نیازی به مجوز ندارد")]
        NotRequired = 584,
    }

}