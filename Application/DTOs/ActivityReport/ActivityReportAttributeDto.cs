using Application.DTOs.Checklist;
using Core.Entities.ActivityReport;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportAttributeDto : BaseDto
    {
        public ActivityReportAttributeType Type { get; set; }
        public string? TypeName { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }

        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }

        public int? StatusTypeId { get; set; }
        public string? StatusTypeName { get; set; }

        public string AttributeKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }

        public ReportFieldType? FieldType { get; set; }
        public string? FieldTypeName { get; set; }

        public string? DefaultValue { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? Step { get; set; }
        public int? MaxLength { get; set; }
        public string? EnumTypeName { get; set; }

        public bool AllowMultipleValues { get; set; }
        public bool IsRequired { get; set; }
        public bool IsReadOnly { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }

        public bool RequiresPerformedFlag { get; set; }
        public bool RequiresNote { get; set; }
        public bool RequiresDuration { get; set; }
        public bool RequiresNumericValue { get; set; }
        public bool RequiresTime { get; set; }
        public bool RequiresDoer { get; set; }

        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        public List<ActivityReportAttributeAssignmentDto> Assignments { get; set; } = new();
    }

    public class ActivityReportAttributeListDto : BaseDto
    {
        public string AttributeKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public ActivityReportAttributeType Type { get; set; }
        public string? TypeName { get; set; }
        public ReportFieldType? FieldType { get; set; }
        public string? FieldTypeName { get; set; }
        public bool IsRequired { get; set; }
    }

    public class ActivityReportAttributeCreateDto
    {
        public ActivityReportAttributeType Type { get; set; } = ActivityReportAttributeType.Value;

        public int? AssetId { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public int? StatusTypeId { get; set; }

        [Required, MaxLength(100)]
        public string AttributeKey { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        public ReportFieldType? FieldType { get; set; }
        public string? DefaultValue { get; set; }
        public string? Unit { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public decimal? Step { get; set; }
        public int? MaxLength { get; set; }
        public string? EnumTypeName { get; set; }

        public bool AllowMultipleValues { get; set; }
        public bool IsRequired { get; set; }
        public bool IsReadOnly { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }

        public bool RequiresPerformedFlag { get; set; } = true;
        public bool RequiresNote { get; set; } = true;
        public bool RequiresDuration { get; set; }
        public bool RequiresNumericValue { get; set; }
        public bool RequiresTime { get; set; }
        public bool RequiresDoer { get; set; }

        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        public List<ActivityReportAttributeAssignmentCreateDto> Assignments { get; set; } = new();
        public List<ChecklistDto> Checklists { get; set; } = new();
    }
}
