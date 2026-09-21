namespace Core.Entities
{
    public class ReportActivityDefinitionEntity : BaseEntity
    {
        public string ActivityKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ActivityTypeId { get; set; }
        public string? Icon { get; set; }
        public int ScopeId { get; set; }
        public int? UnitNumber { get; set; }

        public bool RequiresPerformedFlag { get; set; } = true;
        public bool RequiresNote { get; set; } = true;
        public bool RequiresDuration { get; set; } = false;
        public bool RequiresNumericValue { get; set; } = false;
        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        public int DisplayOrder { get; set; }
        public string? DisplayGroup { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual SystemEnumEntity ActivityType { get; set; } = null!;
        public virtual SystemEnumEntity Scope { get; set; } = null!;
        public virtual ICollection<ReportActivityResultEntity> Results { get; set; } = new List<ReportActivityResultEntity>();
    }
}
