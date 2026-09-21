namespace Application.DTOs
{
    public class ReportActivityDefinitionDto
    {
        public int Id { get; set; }
        public string ActivityKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ActivityTypeId { get; set; }
        public string? ActivityTypeName { get; set; }
        public string? Icon { get; set; }
        public int ScopeId { get; set; }
        public string? ScopeName { get; set; }
        public int? UnitNumber { get; set; }
        public bool RequiresPerformedFlag { get; set; }
        public bool RequiresNote { get; set; }
        public bool RequiresDuration { get; set; }
        public bool RequiresNumericValue { get; set; }
        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }
        public int DisplayOrder { get; set; }
        public string? DisplayGroup { get; set; }
        public bool IsActive { get; set; }
    }
}
