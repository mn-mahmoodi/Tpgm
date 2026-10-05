namespace Application.DTOs.OperationReport
{
    public class ActivityHistoryDto
    {
        public int AttributeId { get; set; }
        public int? OperationReportId { get; set; }
        public DateTime? ReportDate { get; set; }
        public DateTime? StartTime { get; set; }
        public int? DurationMinutes { get; set; }
        public int? PerformedById { get; set; }
        public string? PerformedByName { get; set; }
        public decimal? TotalCost { get; set; }
        public string? Notes { get; set; }
        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public int ResultStatusId { get; set; }
        public string? ResultStatusTitle { get; set; }
    }
}
