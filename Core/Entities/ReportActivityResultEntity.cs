namespace Core.Entities
{
    public class ReportActivityResultEntity : BaseEntity
    {
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int ActivityDefinitionId { get; set; }

        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
        public int? DurationMinutes { get; set; }
        public decimal? NumericValue { get; set; }
        public DateTime? PerformedAt { get; set; }
        public int? PerformedById { get; set; }

        public virtual OperationReportEntity OperationReport { get; set; } = null!;
        public virtual OperationReportItemEntity? OperationReportItem { get; set; }
        public virtual ReportActivityDefinitionEntity ActivityDefinition { get; set; } = null!;
        public virtual UserEntity? PerformedBy { get; set; }
    }
}
