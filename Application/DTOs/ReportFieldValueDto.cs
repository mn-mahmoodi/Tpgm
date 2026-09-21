namespace Application.DTOs
{
    public class ReportFieldValueDto
    {
        public int Id { get; set; }
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int FieldDefinitionId { get; set; }
        public string? FieldKey { get; set; }
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Remarks { get; set; }
    }
}
