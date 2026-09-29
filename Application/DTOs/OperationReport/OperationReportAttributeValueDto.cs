namespace Application.DTOs.OperationReport
{
    public class OperationReportAttributeValueDto : BaseDto
    {
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int AttributeId { get; set; }
        public string? AttributeKey { get; set; }
        public string? Title { get; set; }

        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }
    }

    public class CreateOperationReportAttributeValueDto
    {
        public int AttributeId { get; set; }
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }
    }
}
