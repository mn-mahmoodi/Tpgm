using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityDto : BaseDto<int>
    {

        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public MaintenanceActivityType? Type { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int? EstimatedDurationMinutes { get; set; }

        // ⭐ enum (XxxId حذف شد)
        public SkillLevel? RequiredSkillLevel { get; set; }
        public MaintenanceExecutionLevel? ExecutionLevel { get; set; }
        public MaintenanceTaskType? TaskType { get; set; }
        public MaintenanceCriticality? Criticality { get; set; }
        public MaintenanceTriggerType? TriggerType { get; set; }

        public int? CrewSize { get; set; }
        public int SortOrder { get; set; }

        // Isolation
        public bool RequiresElectricalIsolation { get; set; }
        public bool RequiresMechanicalIsolation { get; set; }
        public bool RequiresProcessIsolation { get; set; }
        public bool RequiresSimulation { get; set; }
        public string? IsolationNotes { get; set; }

        // Permits
        public bool RequiresHotWorkPermit { get; set; }
        public bool RequiresConfinedSpacePermit { get; set; }
        public bool RequiresHeightPermit { get; set; }
        public bool RequiresExcavationPermit { get; set; }
        public bool RequiresRadiographyPermit { get; set; }
        public bool RequiresLiftingPermit { get; set; }
        public bool RequiresElectricalIsolationPermit { get; set; }

        // HSE
        public bool RequiresGasTesting { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }
        public RiskLevel? RiskLevel { get; set; }
        public string? HSENotes { get; set; }

        // Tools
        public string? RequiredTools { get; set; }
        public string? SpecialTools { get; set; }
        public string? MeasuringInstruments { get; set; }
        public string? RequiredPPE { get; set; }

        // Parts
        public string? Consumables { get; set; }
        public string? SpareParts { get; set; }

        // Reference
        public string? ReferenceDocument { get; set; }
        public string? ProcedureSteps { get; set; }
        public string? AcceptanceCriteria { get; set; }

        // Inheritance
        public int? SourceActivityId { get; set; }
        public bool IsInherited { get; set; }
        public bool IsOverridden { get; set; }
        public bool IsActive { get; set; } = true;

        // ⭐ نام‌های نمایشی (از IEnumLabelProvider یا navigation)
        public string? ActivityTypeName { get; set; }
        public string? TaskTypeName { get; set; }
        public string? CriticalityName { get; set; }
        public string? TriggerTypeName { get; set; }
        public string? RiskLevelName { get; set; }
        public string? RequiredSkillLevelName { get; set; }
        public string? ExecutionLevelName { get; set; }
        public string? SourceActivityName { get; set; }
        public string? SourceLevel { get; set; }

        // Assignment snapshot (از اولین assignment)
        public int? AssetId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssignmentId { get; set; }
        public int? TriggerTypeIdSnapshot { get; set; }      // ⚠️ legacy — از انتساب
        public int? IntervalValue { get; set; }
        public int? IntervalUnitId { get; set; }
        public decimal? IntervalOperatingHours { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }
        public int? EventTypeId { get; set; }

        public List<MaintenanceActivityAssignmentDto> Assignments { get; set; } = new();

    }
}
