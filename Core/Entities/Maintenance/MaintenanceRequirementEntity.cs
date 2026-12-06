using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    public class MaintenanceRequirementEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        public int RequirementTypeId { get; set; }

        public PermitType? PermitType { get; set; }
        public HSEClearanceType? HSEClearanceType { get; set; }

        public bool IsMandatory { get; set; } = true;
        public string? Condition { get; set; }

        public int? ValidityHours { get; set; }
        public int? DefaultExpiryHours { get; set; }

        public bool RequiresGasTest { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }

        public RiskLevel? RiskLevel { get; set; }
        public string? Notes { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; } = true;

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