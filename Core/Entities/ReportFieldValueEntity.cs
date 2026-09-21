namespace Core.Entities
{
    public class ReportFieldValueEntity : BaseEntity
    {
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int FieldDefinitionId { get; set; }

        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Remarks { get; set; }

        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual OperationReportItemEntity? OperationReportItem { get; set; }
        public virtual ReportFieldDefinitionEntity FieldDefinition { get; set; } = null!;
    }
}
