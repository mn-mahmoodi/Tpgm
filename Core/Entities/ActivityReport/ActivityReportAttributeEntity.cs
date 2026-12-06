using Core.Entities.Asset;
using Core.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities.ActivityReport
{
    public class ActivityReportAttributeEntity : BaseEntity
    {
        public ActivityReportAttributeType Type { get; set; } = ActivityReportAttributeType.Value;

        // مالکیت (برای نوع‌های Asset و Activity)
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

        // تنظیمات فیلد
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

        // الزامات اطلاعات تکمیلی (برای نوع Activity و Asset)
        public bool RequiresPerformedFlag { get; set; } = true;
        public bool RequiresNote { get; set; } = true;
        public bool RequiresDuration { get; set; } = false;
        public bool RequiresNumericValue { get; set; } = false;
        public bool RequiresTime { get; set; } = false;
        public bool RequiresDoer { get; set; } = false;

        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        // روابط
        public virtual SystemEnumEntity? StatusType { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual AssetEntity? Asset { get; set; }

        public virtual ICollection<ActivityReportAttributeAssignmentEntity> Assignments { get; set; } = new List<ActivityReportAttributeAssignmentEntity>();
        public virtual ICollection<ActivityReportAttributeValueEntity> Values { get; set; } = new List<ActivityReportAttributeValueEntity>();
        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; } = new List<MaintenanceChecklistAssignmentEntity>();
    }

    public enum ActivityReportAttributeType : short
    {
        [EnumMeta("دارایی")]
        Asset = 1691,

        [EnumMeta("فعالیت")]
        Activity = 1692,

        [EnumMeta("مقدار")]
        Value = 1693
    }

    public enum ReportFieldType : short
    {
        [EnumMeta("عددی")]
        Number = 1701,

        [EnumMeta("متن کوتاه")]
        Text = 1702,

        [EnumMeta("متن بلند")]
        TextArea = 1703,

        [EnumMeta("بله/خیر")]
        Boolean = 1704,

        [EnumMeta("تاریخ")]
        Date = 1705,

        [EnumMeta("ساعت")]
        Time = 1706,

        [EnumMeta("انتخابی")]
        Select = 1707,

        [EnumMeta("چندانتخابی")]
        MultiSelect = 1708
    }
}
