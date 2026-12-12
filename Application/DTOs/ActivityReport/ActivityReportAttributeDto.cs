using Core.Entities;
using Core.Enums;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportAttributeDto : BaseDto
    {
        public  ActivityReportAttributeType Type { get; set; }
        public string? TypeName { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }
        public string? MaintenanceActivityTitle { get; set; }
        public int? StatusTypeId { get; set; }
        public string? StatusTypeName { get; set; }

        public ReportFieldType FieldType { get; set; }
        public string? FieldTypeName { get; set; }
        public int AttributeId { get; set; }
        public string? AttributeName { get; set; }
        public string? AttributeCode { get; set; }
        
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
        public string? DefaultValue { get; set; }
        public string? ValidationRule { get; set; }
        public string? HelpText { get; set; }
        public bool IsActive { get; set; }
    }

    public class ActivityReportAttributeListDto : BaseDto
    {
        public string? TypeName { get; set; }
        public string? AttributeName { get; set; }
        public string? FieldTypeName { get; set; }
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class ActivityReportAttributeCreateDto
    {
        public int ActivityReportTypeId { get; set; }
        public int AttributeId { get; set; }
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
        public string? DefaultValue { get; set; }
        public string? ValidationRule { get; set; }
        public string? HelpText { get; set; }
    }

    public class ActivityReportAttributeUpdateDto
    {
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
        public string? DefaultValue { get; set; }
        public string? ValidationRule { get; set; }
        public string? HelpText { get; set; }
        public bool IsActive { get; set; }
    }
}
