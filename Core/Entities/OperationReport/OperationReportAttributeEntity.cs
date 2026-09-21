namespace Core.Entities
{
    /// <summary>
    /// انتساب دارایی به یک نیازمندی/زمینه مشخص در فرم‌ها و گزارش‌ها
    /// مشخص می‌کند چه دارایی(هایی) در کدام زمینه (مثلاً لیست سراسری یا لیست واحدی)
    /// در گزارش روزانه بهره‌برداری ظاهر شوند.
    /// </summary>
    public class OperationReportAttributeEntity : BaseEntity
    {
        /// <summary>
        /// نوع نیازمندی/زمینه استفاده (SystemEnumTypes.ReportRequirementType)
        /// مثلاً: OperationDailyReportGlobal ، OperationDailyReportUnit
        /// </summary>
        public int RequirementTypeId { get; set; }

        /// <summary>
        /// دارایی مرتبط
        /// </summary>
        public int? AssetId { get; set; }

        public int? VisitTypeId { get; set; }   // SystemEnumTypes.VisitType

        /// <summary>
        /// شماره واحد (اختیاری) – برای نیازمندی‌های مرتبط با واحد خاص
        /// </summary>
        public int? UnitNumber { get; set; }

        /// <summary>
        /// شناسه وضعیت والد مجاز برای این دارایی (SystemEnumTypes.EquipmentStatus)
        /// Child های این رکورد، وضعیت‌های مجاز تجهیز هستند
        /// </summary>
        public int? AllowedStatusId { get; set; }

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public string? Remarks { get; set; }

        // ===== روابط =====
        public virtual SystemEnumEntity RequirementType { get; set; } = null!;
        public virtual AssetEntity? Asset { get; set; } = null!;
        public virtual SystemEnumEntity? VisitType { get; set; } = null!;
        public virtual SystemEnumEntity? AllowedStatus { get; set; }

    }
}