namespace Core.Entities
{
    public class HSEClearanceEntity : BaseEntity
    {
        public int WorkOrderId { get; set; }
        public int ClearanceTypeId { get; set; }   // SystemEnumTypes.HSEClearanceType
        public DateTime? StartDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int StatusId { get; set; }          // SystemEnumTypes.HSEClearanceStatus (Requested, Approved, Rejected, Cancelled, NotRequired)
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
        public virtual SystemEnumEntity ClearanceType { get; set; } = null!;
        public virtual SystemEnumEntity Status { get; set; } = null!;
        public virtual UserEntity? RequestedBy { get; set; }
        public virtual UserEntity? ApprovedBy { get; set; }
        public virtual UserEntity? FireWatchPerson { get; set; }
        public virtual UserEntity? StandbyPerson { get; set; }
        public virtual MaintenancePermitRequirementEntity? PermitRequirement { get; set; }
        public virtual IsolationCertificateEntity? IsolationCertificate { get; set; }
    }
}