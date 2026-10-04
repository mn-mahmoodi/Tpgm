using System.ComponentModel.DataAnnotations;

namespace Core.Entities.OperationReport
{
    /// <summary>
    /// تعریف یک نیازمندی/فیلد/فعالیت پویا در گزارش بهره‌برداری
    /// می‌تواند فیلد پویا، فعالیت، تجهیز یا بازدید باشد
    /// </summary>
    public class OperationReportAttributeEntity : BaseEntity
    {
        /// <summary>
        /// نوع نیازمندی (SystemEnumTypes.ReportRequirementType)
        /// 1 = ReportField (فیلد پویا)
        /// 2 = ReportActivity (فعالیت نگهداری)
        /// 3 = GlobalEquipment (تجهیز مشترک)
        /// 4 = UnitEquipment (تجهیز وابسته به واحد)
        /// 5 = GlobalVisit (بازدید مشترک)
        /// 6 = UnitVisit (بازدید وابسته به واحد)
        /// </summary>
        public int RequirementTypeId { get; set; }

        /// <summary>
        /// دامنه (SystemEnumTypes.ReportFieldScope)
        /// 1 = ReportLevel, 2 = UnitLevel, 3 = GlobalEquipment
        /// </summary>
        public int ScopeId { get; set; }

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
        public int? FieldTypeId { get; set; }        // SystemEnumTypes.ReportFieldType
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

        // ===== تنظیمات عمومی =====
        public int? ReportTypeId { get; set; }
        public string? DisplayGroup { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public string? VisibilityConditionJson { get; set; }
        public string? Remarks { get; set; }

        // ============================================================
        // ⭐ فیلدهای چیدمان داینامیک (Grid Layout)
        // ============================================================
        /// <summary>
        /// عرض کنترل روی Grid (تعداد ستون از ۱۲ ستون)
        /// مقادیر مجاز: 1 تا 12 (پیش‌فرض: 6 = نصف عرض)
        /// مثال: 3 = یک‌چهارم، 4 = یک‌سوم، 6 = نصف، 12 = تمام‌عرض
        /// </summary>
        [Range(1, 12)]
        public int GridCols { get; set; } = 6;

        /// <summary>
        /// ارتفاع کنترل روی Grid (تعداد ردیف)
        /// پیش‌فرض: 1 (یک ردیف)
        /// مقادیر معمول: 1 (نرمال), 2 (متوسط), 3 (بلند برای textarea)
        /// </summary>
        [Range(1, 12)]
        public int GridRows { get; set; } = 1;

        /// <summary>
        /// شروع ردیف جدید قبل از این کنترل؟
        /// اگر true باشد، این کنترل در یک ردیف جدید شروع می‌شود.
        /// </summary>
        public bool GridBreakBefore { get; set; } = false;

        /// <summary>
        /// در موبایل، همیشه تمام‌عرض شود؟
        /// اگر true باشد، در صفحه‌های کوچک‌تر از 768px، GridCols نادیده گرفته می‌شود و 12 می‌شود.
        /// پیش‌فرض: true (توصیه‌شده)
        /// </summary>
        public bool GridMobileFullWidth { get; set; } = true;

        /// <summary>
        /// ترتیب نمایش در Grid (برای مرتب‌سازی سریع، جدا از DisplayOrder)
        /// </summary>
        public int GridOrder { get; set; } = 0;

        // ===== روابط =====
        public virtual SystemEnumEntity RequirementType { get; set; } = null!;
        public virtual SystemEnumEntity Scope { get; set; } = null!;
        public virtual SystemEnumEntity? FieldType { get; set; }
        public virtual SystemEnumEntity? AllowedStatus { get; set; }
        public virtual SystemEnumEntity? Department { get; set; }
        public virtual MaintenanceActivityEntity? MaintenanceActivity { get; set; }
        public virtual OperationReportTypeEntity? ReportType { get; set; }
        public virtual AssetEntity? Asset { get; set; }

        /// <summary>
        /// مقادیر ثبت‌شده در گزارش‌ها
        /// </summary>
        public virtual ICollection<OperationReportAttributeValueEntity> Values { get; set; }
            = new List<OperationReportAttributeValueEntity>();

        /// <summary>
        /// نتایج فعالیت‌ها
        /// </summary>
        public virtual ICollection<MaintenanceActivityResultEntity> ActivityResults { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        /// <summary>
        /// تغییرات وضعیت دارایی
        /// </summary>
        public virtual ICollection<AssetStatusEntity> AssetStatuses { get; set; }
            = new List<AssetStatusEntity>();
    }
}
