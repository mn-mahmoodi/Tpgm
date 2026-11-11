using Core.Entities.Asset;
using Core.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities.ActivityReport
{
    /// <summary>
    /// تعریف یک نیازمندی/فیلد/فعالیت پویا در گزارش بهره‌برداری
    /// می‌تواند فیلد پویا، فعالیت، تجهیز یا بازدید باشد
    /// </summary>
    public class ActivityReportAttributeEntity : BaseEntity
    {
        /// <summary>
        /// نوع نیازمندی (SystemEnumTypes.ReportRequirementType)
        /// 7011 = ReportField (فیلد پویا)
        /// 7012 = ReportActivity (فعالیت نگهداری)
        /// 7013 = AssetStatus (وضعیت تجهیز)
        /// 7014 = Visit (بازدید)
        /// </summary>
        public ReportRequirementType RequirementType { get; set; } = ReportRequirementType.ReportField;   // ⭐ enum (ReportRequirementType) — smallint؛ جایگزین RequirementTypeId + navigation

        // ===== مالکیت =====
        public int? AssetId { get; set; }
        public int? UnitNumber { get; set; }
        public int? DepartmentId { get; set; }

        // ===== اطلاعات پایه =====
        [Required, MaxLength(100)]
        public string AttributeKey { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        // ===== فیلد پویا =====
        public ReportFieldType? FieldType { get; set; }   // ⭐ enum (ReportFieldType) — smallint؛ جایگزین FieldTypeId + navigation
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

        // ===== فعالیت/بازدید =====
        /// <summary>
        /// ارجاع به MaintenanceActivityEntity (اختیاری)
        /// اگر پر باشد، این Attribute یک فعالیت نگهداری یا یک بازدید مشخص است.
        /// برای فعالیت‌های نگهداری: RequirementTypeId = 7012
        /// برای بازدیدها: RequirementTypeId = 1511
        /// تشخیص اینکه این MaintenanceActivity یک بازدید است یا فعالیتِ جاری،
        /// از روی فیلد ActivityTypeId در MaintenanceActivityEntity انجام می‌شود:
        /// 5613 = بازدید (Visit)، 5617 = فعالیت نگهداری جاری (Ongoing Operation) و ...
        /// </summary>
        public int? MaintenanceActivityId { get; set; }

        public bool RequiresPerformedFlag { get; set; } = true;
        public bool RequiresNote { get; set; } = true;
        public bool RequiresDuration { get; set; } = false;
        public bool RequiresNumericValue { get; set; } = false;
        public bool RequiresTime { get; set; } = false;
        public bool RequiresDoer { get; set; } = false;
        public string? NumericFieldLabel { get; set; }
        public string? NumericFieldUnit { get; set; }

        // ===== تجهیز =====
        /// <summary>
        /// شناسه وضعیت والد مجاز (FK به SystemEnum)
        /// - اگر پر باشد، وضعیت‌های مجاز برای این Attribute،
        ///   همه Childهای این وضعیت والد هستند.
        /// - مثال: اگر AllowedStatusId = "AssetStatus" (والد) باشد،
        ///   وضعیت‌های مجاز شامل Available, CheckedOut, UnderRepair, ...
        /// - توجه: لیست دقیق وضعیت‌های مجاز هر دارایی از
        ///   AssetAttributeEntity خوانده می‌شود.
        /// </summary>
        public int? AllowedStatusId { get; set; }

        // ===== روابط =====
        public virtual SystemEnumEntity? AllowedStatus { get; set; }
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual AssetEntity? Asset { get; set; }

        /// <summary>
        /// ⭐ انتساب‌های این Attribute به ترکیب‌های (ReportType, Scope)
        /// تنظیمات چیدمان و نمایش (DisplayOrder, GridCols, IsActive, ...) در هر
        /// انتساب به صورت مستقل ذخیره می‌شود.
        /// </summary>
        public virtual ICollection<ActivityReportAttributeAssignmentEntity> Assignments { get; set; }
            = new List<ActivityReportAttributeAssignmentEntity>();

        /// <summary>
        /// مقادیر ثبت‌شده در گزارش‌ها
        /// </summary>
        public virtual ICollection<ActivityReportAttributeValueEntity> Values { get; set; }
            = new List<ActivityReportAttributeValueEntity>();

        /// <summary>
        /// نتایج فعالیت‌ها
        /// </summary>
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        /// <summary>
        /// تغییرات وضعیت دارایی
        /// </summary>
        public virtual ICollection<AssetStatusHistoryEntity> AssetStatuses { get; set; }
            = new List<AssetStatusHistoryEntity>();

        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
    }

    /// <summary>نوع نیازمندی گزارش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «ReportRequirementType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("ReportRequirementType", Title = "نوع نیازمندی گزارش")]
    public enum ReportRequirementType : short
    {
        /*
         * ReportField	1	1691	فیلد پویا
ReportActivity	2	1692	فعالیت
GlobalEquipment	3	1693	تجهیز مشترک
UnitEquipment	4	1694	تجهیز وابسته به واحد
GlobalVisit	5	1695	بازدید مشترک
UnitVisit	6	1696	بازدید وابسته به واحد
         */
        [EnumMeta("فیلد پویا")]
        ReportField = 1,
        [EnumMeta("فعالیت")]
        ReportActivity = 2,
        [EnumMeta("تجهیز مشترک")]
        GlobalEquipment = 3,
        [EnumMeta("تجهیز وابسته به واحد")]
        UnitEquipment = 4,
        [EnumMeta("بازدید مشترک")]
        GlobalVisit = 5,
        [EnumMeta("بازدید وابسته به واحد")]
        UnitVisit = 6,
    }

    /// <summary>نوع فیلد گزارش. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «ReportFieldType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("ReportFieldType", Title = "نوع فیلد گزارش")]
    public enum ReportFieldType : short
    {
        [EnumMeta("عددی")]
        Number = 1,
        [EnumMeta("متن کوتاه")]
        Text = 2,
        [EnumMeta("متن بلند")]
        TextArea = 3,
        [EnumMeta("بله/خیر")]
        Boolean = 4,
        [EnumMeta("تاریخ")]
        Date = 5,
        [EnumMeta("ساعت")]
        Time = 6,
        [EnumMeta("انتخابی")]
        Select = 7,
        [EnumMeta("چندانتخابی")]
        MultiSelect = 8,
    }
}
