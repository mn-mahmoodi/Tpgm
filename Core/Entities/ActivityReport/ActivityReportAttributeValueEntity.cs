namespace Core.Entities.ActivityReport
{
    /// <summary>
    /// مقدار یک فیلد پویا برای یک گزارش
    /// جایگزین ReportFieldValueEntity
    /// </summary>
    public class ActivityReportAttributeValueEntity : BaseEntity
    {
        /// <summary>
        /// گزارش اصلی
        /// </summary>
        public int ActivityReportId { get; set; }

        /// <summary>
        /// آیتم گزارش (اگر فیلد در سطح واحد/بخش باشد)
        /// اگر null باشد → فیلد در سطح گزارش است
        /// </summary>
        public int? ActivityReportItemId { get; set; }

        /// <summary>
        /// تعریف فیلد
        /// </summary>
        public int AttributeId { get; set; }

        // ===== مقادیر به تفکیک نوع =====
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }

        /// <summary>
        /// توضیحات تکمیلی
        /// </summary>
        public string? Note { get; set; }

        // ===== روابط =====
        public virtual ActivityReportEntity ActivityReport { get; set; } = null!;
        public virtual ActivityReportItemEntity? ActivityReportItem { get; set; }
        public virtual ActivityReportAttributeEntity Attribute { get; set; } = null!;
        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; }
            = new List<MaintenanceChecklistResultEntity>();
    }
}
