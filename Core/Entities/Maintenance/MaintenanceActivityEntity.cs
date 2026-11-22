using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities
{
    /// <summary>
    /// فعالیت قابل انجام در هر برنامه نگهداری یا شناسنامه.
    /// مالکیت از طریق MaintenanceActivityAssignmentEntity انتساب می‌یابد.
    /// الزامات HSE/Permit از طریق MaintenanceRequirementEntity (جدا).
    /// </summary>
    public class MaintenanceActivityEntity : BaseEntity
    {
        // ===== اطلاعات پایه =====
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Code { get; set; }

        // ===== نوع و طبقه‌بندی =====
        /// <summary>SystemEnumTypes.MaintenanceActivityType.</summary>
        public MaintenanceActivityType? Type { get; set; }   // ⭐ enum (MaintenanceActivityType) — smallint؛ جایگزین ActivityTypeId + navigation

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int? EstimatedDurationMinutes { get; set; }

        /// <summary>SystemEnumTypes.SkillLevel.</summary>
        public SkillLevel? RequiredSkillLevel { get; set; }   // ⭐ enum (SkillLevel) — smallint؛ جایگزین RequiredSkillLevelId + navigation

        /// <summary>SystemEnumTypes.MaintenanceExecutionLevel.</summary>
        public MaintenanceExecutionLevel? ExecutionLevel { get; set; }   // ⭐ enum (MaintenanceExecutionLevel) — smallint؛ جایگزین ExecutionLevelId + navigation

        public int? CrewSize { get; set; }
        public int SortOrder { get; set; }


        /// <summary>SystemEnumTypes.MaintenanceTaskType.</summary>
        public MaintenanceTaskType? TaskType { get; set; }   // ⭐ enum (MaintenanceTaskType) — smallint؛ جایگزین TaskTypeId + navigation

        /// <summary>SystemEnumTypes.MaintenanceCriticality.</summary>
        public MaintenanceCriticality? Criticality { get; set; }   // ⭐ enum (MaintenanceCriticality) — smallint؛ جایگزین CriticalityId + navigation

        // ===== محرک اجرا (Trigger) — تعریف پایه =====
        /// <summary>SystemEnumTypes.MaintenanceTriggerType.</summary>
        public MaintenanceTriggerType? TriggerType { get; set; }   // ⭐ enum (MaintenanceTriggerType) — smallint؛ جایگزین TriggerTypeId + navigation

        public int? IntervalHours { get; set; }
        public int? IntervalDays { get; set; }
        public int? IntervalMonths { get; set; }
        public int? IntervalCycles { get; set; }

        [MaxLength(500)]
        public string? ConditionCriteria { get; set; }

        // ===== ابزار و تجهیزات =====
        public string? RequiredTools { get; set; }
        public string? SpecialTools { get; set; }
        public string? MeasuringInstruments { get; set; }

        [MaxLength(500)]
        public string? RequiredPPE { get; set; }

        // ===== مواد مصرفی و قطعات =====
        public string? Consumables { get; set; }
        public string? SpareParts { get; set; }

        // ===== مرجع و مستندات =====
        [MaxLength(200)]
        public string? ReferenceDocument { get; set; }

        public string? ProcedureSteps { get; set; }
        public string? AcceptanceCriteria { get; set; }

        // ===== وراثت و سفارشی‌سازی =====
        public int? SourceActivityId { get; set; }
        public bool IsInherited { get; set; }
        public bool IsOverridden { get; set; }
        public bool IsActive { get; set; } = true;

        // ===== روابط =====
        public virtual ICollection<MaintenanceActivityAssignmentEntity> Assignments { get; set; }
            = new List<MaintenanceActivityAssignmentEntity>();

        public virtual MaintenanceActivityEntity? SourceActivity { get; set; }

        public virtual ICollection<MaintenanceActivityEntity> InheritedActivities { get; set; }
            = new List<MaintenanceActivityEntity>();


        public virtual ICollection<MaintenanceRequirementEntity> Requirements { get; set; }
            = new List<MaintenanceRequirementEntity>();

        public virtual ICollection<MaintenanceActivityResultEntity> Results { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
    }

    /// <summary>سطح مهارت. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «SkillLevel»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("SkillLevel", Title = "سطح مهارت", Description = "مبتدی، متوسط، پیشرفته، خبره")]
    public enum SkillLevel : short
    {
        [EnumMeta("مبتدی", Description = "سطح مبتدی")]
        Beginner = 450,
        [EnumMeta("متوسط", Description = "سطح متوسط")]
        Intermediate = 451,
        [EnumMeta("پیشرفته", Description = "سطح پیشرفته")]
        Advanced = 452,
        [EnumMeta("خبره", Description = "سطح خبره")]
        Expert = 453,
    }

    /// <summary>نوع محرک نگهداری. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceTriggerType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceTriggerType", Title = "نوع محرک نگهداری")]
    public enum MaintenanceTriggerType : short
    {
        [EnumMeta("زمانی")]
        Time = 1,
        [EnumMeta("ساعت کارکرد")]
        OperatingHours = 2,
        [EnumMeta("تعداد سیکل")]
        Cycles = 3,
        [EnumMeta("شرطی")]
        Condition = 4,
        [EnumMeta("رویدادی")]
        Event = 5,
    }

    /// <summary>نوع کار اجرایی. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceTaskType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceTaskType", Title = "نوع کار اجرایی")]
    public enum MaintenanceTaskType : short
    {
        [EnumMeta("بازرسی بصری")]
        VisualInspection = 1,
        [EnumMeta("تعویض روغن")]
        OilChange = 2,
        [EnumMeta("روغن‌کاری")]
        Greasing = 3,
        [EnumMeta("تمیزکاری")]
        Cleaning = 4,
        [EnumMeta("تعویض فیلتر")]
        FilterReplacement = 5,
        [EnumMeta("تعویض تسمه")]
        BeltReplacement = 6,
        [EnumMeta("کالیبراسیون")]
        Calibration = 7,
        [EnumMeta("بالانس و تراز")]
        Alignment = 8,
        [EnumMeta("سفت‌کاری")]
        Tightening = 9,
        [EnumMeta("تست نشتی")]
        LeakTest = 10,
        [EnumMeta("نمونه‌برداری")]
        Sampling = 11,
        [EnumMeta("اورهال")]
        Overhaul = 12,
    }

    /// <summary>سطح اجرای نگهداری. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceExecutionLevel»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceExecutionLevel", Title = "سطح اجرای نگهداری")]
    public enum MaintenanceExecutionLevel : short
    {
        [EnumMeta("اپراتور")]
        Operator = 1,
        [EnumMeta("تکنسین")]
        Technician = 2,
        [EnumMeta("متخصص")]
        Specialist = 3,
        [EnumMeta("سازنده")]
        OEM = 4,
    }

    /// <summary>نوع فعالیت نگهداری. مقدارها = Code رکوردهای SystemEnums (ریشهٔ «MaintenanceActivityType»)؛ در دیتابیس به‌صورت smallint ذخیره می‌شود.</summary>
    [SystemEnumFamily("MaintenanceActivityType", Title = "نوع فعالیت نگهداری")]
    public enum MaintenanceActivityType : short
    {
        [EnumMeta("نگهداری پیشگیرانه")]
        PM = 1600,
        [EnumMeta("نگهداری مبتنی بر وضعیت")]
        CBM = 1601,
        [EnumMeta("بازرسی")]
        Inspection = 1602,
        [EnumMeta("اورهال")]
        Overhaul = 1603,
        [EnumMeta("کالیبراسیون")]
        Calibration = 1604,
        [EnumMeta("پیشگویانه")]
        Predictive = 1605
    }


}