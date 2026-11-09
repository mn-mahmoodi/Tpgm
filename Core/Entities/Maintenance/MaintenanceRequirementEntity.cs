using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// الزامات اجرایی یک فعالیت نگهداری:
    /// پرمیت کار، Gas Test، Fire Watch، Standby Person، JSA، Rescue Plan، سطح ریسک.
    /// یک فعالیت می‌تواند چند الزام داشته باشد (Hot Work + Confined Space + Gas Test).
    /// جایگزین MaintenancePermitRequirementEntity و MaintenanceHSERequirementEntity.
    /// </summary>
    public class MaintenanceRequirementEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        /// <summary>SystemEnumTypes.RequirementType (Permit / HSE / GasTest / JSA / ...).</summary>
        public int RequirementTypeId { get; set; }

        /// <summary>نوع پرمیت در صورت RequirementType = Permit (SystemEnumTypes.PermitType).</summary>
        public int? PermitTypeId { get; set; }

        /// <summary>نوع مجوز HSE در صورت RequirementType = HSE (SystemEnumTypes.HSEClearanceType).</summary>
        public int? HSEClearanceTypeId { get; set; }

        public bool IsMandatory { get; set; } = true;

        [MaxLength(500)]
        public string? Condition { get; set; }

        public int? ValidityHours { get; set; }
        public int? DefaultExpiryHours { get; set; }

        // ===== الزامات همراه =====
        public bool RequiresGasTest { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }

        /// <summary>SystemEnumTypes.RiskLevel.</summary>
        public int? RiskLevelId { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public int Priority { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual MaintenanceActivityEntity Activity { get; set; } = null!;
        public virtual SystemEnumEntity RequirementType { get; set; } = null!;
        public virtual SystemEnumEntity? PermitType { get; set; }
        public virtual SystemEnumEntity? HSEClearanceType { get; set; }
        public virtual SystemEnumEntity? RiskLevel { get; set; }
    }
}