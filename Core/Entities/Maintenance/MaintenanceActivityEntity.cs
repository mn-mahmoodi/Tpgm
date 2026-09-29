using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Entities
{
    /// <summary>
    /// فعالیت قابل انجام در هر برنامه سرویس یا شناسنامه نگهداری
    /// در ۴ سطح استفاده می‌شود: MaintenanceSchedule، CatalogCategory، Catalog، Asset
    /// فقط یکی از ۴ FK مقدار می‌گیرد (Polymorphic Owner - Approach B).
    /// </summary>
    public class MaintenanceActivityEntity : BaseEntity
    {
        // ===== مالکیت (فقط یکی مقدار می‌گیرد) =====
        public int? MaintenanceScheduleId { get; set; }
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        // ===== اطلاعات پایه =====
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ActivityCode { get; set; }

        public string? Description { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public int? RequiredSkillLevelId { get; set; }   // SystemEnumTypes.SkillLevel
        public int? ExecutionLevelId { get; set; }        // SystemEnumTypes.MaintenanceExecutionLevel
        public int? CrewSize { get; set; }
        public int SortOrder { get; set; }

        // ===== نوع و طبقه‌بندی =====
        public int? ActivityTypeId { get; set; }          // SystemEnumTypes.MaintenanceActivityType
        public int? TaskTypeId { get; set; }              // SystemEnumTypes.MaintenanceTaskType
        public int? CriticalityId { get; set; }           // SystemEnumTypes.MaintenanceCriticality

        // ===== محرک اجرا (Trigger) =====
        public int? TriggerTypeId { get; set; }           // SystemEnumTypes.MaintenanceTriggerType
        public int? IntervalHours { get; set; }
        public int? IntervalDays { get; set; }
        public int? IntervalMonths { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }

        // ===== ایزوله (Isolation) =====
        public bool RequiresElectricalIsolation { get; set; }
        public bool RequiresMechanicalIsolation { get; set; }
        public bool RequiresProcessIsolation { get; set; }
        public bool RequiresSimulation { get; set; }

        [MaxLength(500)]
        public string? IsolationNotes { get; set; }

        // ===== پرمیت‌های کار (Permit to Work) =====
        public bool RequiresHotWorkPermit { get; set; }
        public bool RequiresConfinedSpacePermit { get; set; }
        public bool RequiresHeightPermit { get; set; }
        public bool RequiresExcavationPermit { get; set; }
        public bool RequiresRadiographyPermit { get; set; }
        public bool RequiresLiftingPermit { get; set; }
        public bool RequiresElectricalIsolationPermit { get; set; }

        // ===== الزامات HSE =====
        public bool RequiresGasTesting { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }
        public int? RiskLevelId { get; set; }             // SystemEnumTypes.RiskLevel

        [MaxLength(1000)]
        public string? HSENotes { get; set; }

        // ===== ابزار و تجهیزات =====
        public string? RequiredTools { get; set; }
        public string? SpecialTools { get; set; }
        public string? MeasuringInstruments { get; set; }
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

        // ===== روابط (Navigation) =====
        public virtual MaintenanceScheduleEntity? Schedule { get; set; }
        public virtual CatalogCategoryEntity? CatalogCategory { get; set; }
        public virtual CatalogEntity? Catalog { get; set; }
        public virtual AssetEntity? Asset { get; set; }
        public virtual MaintenanceActivityEntity? SourceActivity { get; set; }

        public virtual SystemEnumEntity? ActivityType { get; set; }
        public virtual SystemEnumEntity? TaskType { get; set; }
        public virtual SystemEnumEntity? TriggerType { get; set; }
        public virtual SystemEnumEntity? Criticality { get; set; }
        public virtual SystemEnumEntity? RequiredSkillLevel { get; set; }
        public virtual SystemEnumEntity? ExecutionLevel { get; set; }
        public virtual SystemEnumEntity? RiskLevel { get; set; }

        public virtual ICollection<MaintenanceActivityEntity> InheritedActivities { get; set; }
            = new List<MaintenanceActivityEntity>();

        public virtual ICollection<MaintenanceChecklistItemEntity> ChecklistItems { get; set; }
            = new List<MaintenanceChecklistItemEntity>();

        public virtual ICollection<MaintenancePermitRequirementEntity> PermitRequirements { get; set; }
            = new List<MaintenancePermitRequirementEntity>();

        public virtual ICollection<MaintenanceHSERequirementEntity> HSERequirements { get; set; }
            = new List<MaintenanceHSERequirementEntity>();

        public virtual ICollection<MaintenanceActivityResultEntity> Results { get; set; }
            = new List<MaintenanceActivityResultEntity>();
    }
}
