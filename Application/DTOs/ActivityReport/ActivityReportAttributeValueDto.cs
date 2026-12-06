using Application.DTOs.Asset;
using Application.DTOs.Checklist;
using Application.DTOs.Maintenance;
using Core.Entities.ActivityReport;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportAttributeValueDto : BaseDto
    {
        public int ActivityReportId { get; set; }
        public int AttributeId { get; set; }
        public string? AttributeKey { get; set; }

        // ⭐ فیلدهای Snapshot (برای رندر در فرانت‌اند)
        public int ScopeId { get; set; }
        public int DisplayOrder { get; set; }
        public int GridCols { get; set; }
        public int GridRows { get; set; }
        public bool GridBreakBefore { get; set; }
        public bool GridMobileFullWidth { get; set; }
        // ⭐ اطلاعات Attribute (برای رندر عنوان، نوع فیلد و ...)
        public string? Title { get; set; }
        public ActivityReportAttributeType Type { get; set; }
        public ReportFieldType? FieldType { get; set; }
        public bool RequiresNote { get; set; }
        public bool RequiresPerformedFlag { get; set; }
        public bool IsRequired { get; set; }
        // مقادیر
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }

        // Previous values (read-only enrichment)
        public string? PreviousStringValue { get; set; }
        public decimal? PreviousNumericValue { get; set; }
        public bool? PreviousBooleanValue { get; set; }
        public DateTime? PreviousDateValue { get; set; }
        public TimeSpan? PreviousTimeValue { get; set; }
        public string? PreviousJsonValue { get; set; }
        public DateTime? PreviousRecordedAt { get; set; }

        public List<ChecklistResultDto> ChecklistResults { get; set; } = new();
    }

    public class ModifyActivityReportAttributeValueDto
    {
        public int Id { get; set; }
        public int AttributeId { get; set; }
        public string? StringValue { get; set; }
        public decimal? NumericValue { get; set; }
        public bool? BooleanValue { get; set; }
        public DateTime? DateValue { get; set; }
        public TimeSpan? TimeValue { get; set; }
        public string? JsonValue { get; set; }
        public string? Note { get; set; }

        public CreateAssetStatusDto? AssetStatus { get; set; }
        public CreateMaintenanceActivityResultDto? ActivityResult { get; set; }
        public List<CreateChecklistResultDto>? ChecklistResults { get; set; } = new();
    }

}
