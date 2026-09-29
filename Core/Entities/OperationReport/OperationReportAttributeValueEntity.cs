namespace Core.Entities.OperationReport
{
    /// <summary>
    /// مقدار یک فیلد پویا برای یک گزارش
    /// جایگزین ReportFieldValueEntity
    /// </summary>
    public class OperationReportAttributeValueEntity : BaseEntity
    {
        /// <summary>
        /// گزارش اصلی
        /// </summary>
        public int OperationReportId { get; set; }

        /// <summary>
        /// آیتم گزارش (اگر فیلد در سطح واحد/بخش باشد)
        /// اگر null باشد → فیلد در سطح گزارش است
        /// </summary>
        public int? OperationReportItemId { get; set; }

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
        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual OperationReportItemEntity? OperationReportItem { get; set; }
        public virtual OperationReportAttributeEntity Attribute { get; set; } = null!;
    }
}
