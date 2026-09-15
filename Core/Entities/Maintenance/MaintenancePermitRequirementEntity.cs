using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// نیازمندی پرمیت برای یک فعالیت نگهداری خاص
    /// یک فعالیت می‌تواند چند پرمیت داشته باشد (Hot Work + Confined Space)
    /// </summary>
    public class MaintenancePermitRequirementEntity : BaseEntity
    {
        public int MaintenanceActivityId { get; set; }

        /// <summary>
        /// نوع پرمیت (SystemEnumTypes.PermitType)
        /// </summary>
        public int PermitTypeId { get; set; }

        /// <summary>
        /// آیا این پرمیت اجباری است یا توصیه‌شده؟
        /// </summary>
        public bool IsMandatory { get; set; } = true;

        /// <summary>
        /// شرایط خاص (مثلاً "فقط در صورت کار روی تجهیزات در حال کار")
        /// </summary>
        [MaxLength(500)]
        public string? Condition { get; set; }

        /// <summary>
        /// مدت اعتبار پرمیت (ساعت)
        /// </summary>
        public int? ValidityHours { get; set; }

        public bool RequiresGasTest { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual MaintenanceActivityEntity Activity { get; set; } = null!;
        public virtual SystemEnumEntity PermitType { get; set; } = null!;
    }
}
