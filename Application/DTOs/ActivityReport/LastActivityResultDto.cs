namespace Application.DTOs.ActivityReport
{
    public class LastActivityResultDto
    {
        public int AttributeId { get; set; }
        public DateTime? StartTime { get; set; }
        public int? DurationMinutes { get; set; }
        public int? PerformedById { get; set; }
        public string? PerformedByName { get; set; }
        public decimal? TotalCost { get; set; }
        public string? Notes { get; set; }
        public string? Findings { get; set; }
        public int? ActivityReportId { get; set; }
        public DateTime? ReportDate { get; set; }
    }

}
