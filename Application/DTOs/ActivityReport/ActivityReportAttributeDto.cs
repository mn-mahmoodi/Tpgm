using Application.DTOs.Checklist;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ActivityReport
{
    // ============================================================
    // ⭐ انتساب یک Attribute به یک ترکیب (ReportType, Scope)
    // تنظیمات چیدمان و نمایش برای هر ترکیب مستقل است
    // ============================================================
    public class AttributeAssignmentDto
    {
        public int Id { get; set; }
        public int ReportTypeId { get; set; }
        public string? ReportTypeTitle { get; set; }
        public int ScopeId { get; set; }
        public string? ScopeTitle { get; set; }
        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }
        public int GridCols { get; set; } = 6;
        public int GridRows { get; set; } = 1;
        public bool GridBreakBefore { get; set; } = false;
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; } = 0;
    }

    public class CreateAttributeAssignmentDto
    {
        public int ReportTypeId { get; set; }
        public int ScopeId { get; set; }
        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        [Range(1, 12)] public int GridCols { get; set; } = 6;
        [Range(1, 12)] public int GridRows { get; set; } = 1;
        public bool GridBreakBefore { get; set; } = false;
        public bool GridMobileFullWidth { get; set; } = true;
        public int GridOrder { get; set; } = 0;
    }

    public class ActivityReportAttributeDto : BaseDto
    {
        public int RequirementTypeId { get; set; }
        public string? RequirementTypeName { get; set; }
        public int? AssetId { get; set; }
        public string? AssetName { get; set; }
        public int? UnitNumber { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string AttributeKey { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string? Icon { get; set; }

        public int? FieldTypeId { get; set; }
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

        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityName { get; set; }
        public bool RequiresPerformedFlag { get; set; }
        public bool RequiresNote { get; set; }
        public bool RequiresDuration { get; set; }
        public bool RequiresNumericValue { get; set; }
        public bool RequiresTime { get; set; }
        public bool RequiresDoer { get; set; }
        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        public int? AllowedStatusId { get; set; }
        public string? AllowedStatusName { get; set; }

        /// <summary>
        /// ⭐ انتساب‌های این Attribute به ترکیب‌های (ReportType, Scope)
        /// هر انتساب چیدمان و وضعیت فعال/غیرفعال خود را دارد
        /// </summary>
        public List<AttributeAssignmentDto> Assignments { get; set; } = new();
        public List<ChecklistDto> Checklists { get; set; } = new List<ChecklistDto>();
    }

    public class CreateActivityReportAttributeDto
    {
        public int RequirementTypeId { get; set; }
        public int? AssetId { get; set; }
        public int? UnitNumber { get; set; }
        public int? DepartmentId { get; set; }

        [Required, MaxLength(100)]
        public string AttributeKey { get; set; } = "";

        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        public int? FieldTypeId { get; set; }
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

        public int? MaintenanceActivityId { get; set; }
        public bool RequiresPerformedFlag { get; set; }
        public bool RequiresNote { get; set; }
        public bool RequiresDuration { get; set; }
        public bool RequiresNumericValue { get; set; }
        public bool RequiresTime { get; set; }
        public bool RequiresDoer { get; set; }
        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        public int? AllowedStatusId { get; set; }

        /// <summary>
        /// ⭐ انتساب‌های این Attribute به ترکیب‌های (ReportType, Scope) با چیدمان هر کدام
        /// </summary>
        public List<CreateAttributeAssignmentDto> Assignments { get; set; } = new();
        public List<int> Checklists { get; set; } = new List<int>(); // ⭐ شناسه چک‌لیست‌های انتخاب‌شده
    }
}
