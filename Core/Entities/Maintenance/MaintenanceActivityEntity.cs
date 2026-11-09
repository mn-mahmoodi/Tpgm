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
        public string? ActivityCode { get; set; }

        public string? Description { get; set; }

        public int? EstimatedDurationMinutes { get; set; }

        /// <summary>SystemEnumTypes.SkillLevel.</summary>
        public int? RequiredSkillLevelId { get; set; }

        /// <summary>SystemEnumTypes.MaintenanceExecutionLevel.</summary>
        public int? ExecutionLevelId { get; set; }

        public int? CrewSize { get; set; }
        public int SortOrder { get; set; }

        // ===== نوع و طبقه‌بندی =====
        /// <summary>SystemEnumTypes.MaintenanceActivityType.</summary>
        public int? ActivityTypeId { get; set; }

        /// <summary>SystemEnumTypes.MaintenanceTaskType.</summary>
        public int? TaskTypeId { get; set; }

        /// <summary>SystemEnumTypes.MaintenanceCriticality.</summary>
        public int? CriticalityId { get; set; }

        // ===== محرک اجرا (Trigger) — تعریف پایه =====
        /// <summary>SystemEnumTypes.MaintenanceTriggerType.</summary>
        public int? TriggerTypeId { get; set; }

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

        public virtual SystemEnumEntity? ActivityType { get; set; }
        public virtual SystemEnumEntity? TaskType { get; set; }
        public virtual SystemEnumEntity? TriggerType { get; set; }
        public virtual SystemEnumEntity? Criticality { get; set; }
        public virtual SystemEnumEntity? RequiredSkillLevel { get; set; }
        public virtual SystemEnumEntity? ExecutionLevel { get; set; }

        public virtual ICollection<MaintenanceRequirementEntity> Requirements { get; set; }
            = new List<MaintenanceRequirementEntity>();

        public virtual ICollection<MaintenanceActivityResultEntity> Results { get; set; }
            = new List<MaintenanceActivityResultEntity>();

        public virtual ICollection<MaintenanceChecklistAssignmentEntity> ChecklistAssignments { get; set; }
            = new List<MaintenanceChecklistAssignmentEntity>();
    }
}