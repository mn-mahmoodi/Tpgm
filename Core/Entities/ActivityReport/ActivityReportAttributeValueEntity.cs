namespace Core.Entities.ActivityReport
{
    /// <summary>
    /// مقدار یک فیلد پویا برای یک گزارش
    /// جایگزین ReportFieldValueEntity
    /// </summary>
    public class ActivityReportAttributeValueEntity : BaseEntity
    {
        public int ActivityReportId { get; set; }
        public int AttributeId { get; set; }
        // ⭐ فیلدهای Snapshot از روی Assignment
        public int ScopeId { get; set; }
        public int DisplayOrder { get; set; }
        public int GridCols { get; set; }
        public int GridRows { get; set; }
        public bool GridBreakBefore { get; set; }
        public bool GridMobileFullWidth { get; set; }
        // ===== مقادیر به تفکیک نوع =====
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }

        public string? Note { get; set; }

        // ===== روابط =====
        public virtual ActivityReportEntity ActivityReport { get; set; } = null!;
        public virtual ActivityReportAttributeEntity Attribute { get; set; } = null!;
        public virtual ICollection<MaintenanceChecklistResultEntity> ChecklistResults { get; set; } = new List<MaintenanceChecklistResultEntity>();
    }
}
