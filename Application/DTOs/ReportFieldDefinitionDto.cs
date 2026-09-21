namespace Application.DTOs
{
    public class ReportFieldDefinitionDto
    {
        public int Id { get; set; }
        public string FieldKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int FieldTypeId { get; set; }
        public string? FieldTypeName { get; set; }
        public int ScopeId { get; set; }
        public string? ScopeName { get; set; }
        public int? UnitNumber { get; set; }
        public bool IsRequired { get; set; }
        public bool IsReadOnly { get; set; }
        public string? DefaultValue { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? Step { get; set; }
        public int? MaxLength { get; set; }
        public string? EnumTypeName { get; set; }
        public bool AllowMultipleValues { get; set; }
        public string? VisibilityConditionJson { get; set; }
        public int DisplayOrder { get; set; }
        public string? DisplayGroup { get; set; }
        public bool IsActive { get; set; }
    }
}
