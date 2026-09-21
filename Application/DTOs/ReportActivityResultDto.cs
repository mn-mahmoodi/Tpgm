namespace Application.DTOs
{
    public class ReportActivityResultDto
    {
        public int Id { get; set; }
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int ActivityDefinitionId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
        public int? DurationMinutes { get; set; }
        public decimal? NumericValue { get; set; }
        public DateTime? PerformedAt { get; set; }
        public int? PerformedById { get; set; }
    }
}
