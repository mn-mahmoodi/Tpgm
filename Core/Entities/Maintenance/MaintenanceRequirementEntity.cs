using Core.Enums;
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
        public PermitType? PermitType { get; set; }   // ⭐ enum (PermitType) — smallint؛ جایگزین PermitTypeId + navigation

        /// <summary>نوع مجوز HSE در صورت RequirementType = HSE (SystemEnumTypes.HSEClearanceType).</summary>
        public HSEClearanceType? HSEClearanceType { get; set; }   // ⭐ enum (HSEClearanceType) — smallint؛ جایگزین HSEClearanceTypeId + navigation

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
        public RiskLevel? RiskLevel { get; set; }   // ⭐ enum (RiskLevel) — smallint؛ جایگزین RiskLevelId + navigation

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public int Priority { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual MaintenanceActivityEntity Activity { get; set; } = null!;
        public virtual SystemEnumEntity RequirementType { get; set; } = null!;
    }

    /// <summary>سطح ریسک. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «RiskLevel»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("RiskLevel", Title = "سطح ریسک")]
    public enum RiskLevel : short
    {
        [EnumMeta("کم", Color = "#28a745")]
        Low = 1,
        [EnumMeta("متوسط", Color = "#ffc107")]
        Medium = 2,
        [EnumMeta("بالا", Color = "#fd7e14")]
        High = 3,
        [EnumMeta("بحرانی", Color = "#dc3545")]
        Critical = 4,
    }

    /// <summary>نوع پرمیت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «PermitType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("PermitType", Title = "نوع پرمیت")]
    public enum PermitType : short
    {
        [EnumMeta("پرمیت کار گرم")]
        HotWork = 1,
        [EnumMeta("پرمیت کار سرد")]
        ColdWork = 2,
        [EnumMeta("ورود به فضای بسته")]
        ConfinedSpace = 3,
        [EnumMeta("کار در ارتفاع")]
        WorkingAtHeight = 4,
        [EnumMeta("ایزوله الکتریکی")]
        ElectricalIsolation = 5,
        [EnumMeta("پرتونگاری صنعتی")]
        Radiography = 6,
        [EnumMeta("حفاری")]
        Excavation = 7,
        [EnumMeta("باربرداری")]
        Lifting = 8,
    }

}