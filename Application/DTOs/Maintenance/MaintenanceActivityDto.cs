namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityDto : BaseDto<int>
    {
        // Owner (exactly one)
        public int? MaintenanceScheduleId { get; set; }
        public int? CatalogCategoryId { get; set; }
        public int? CatalogId { get; set; }
        public int? AssetId { get; set; }

        // Basic info
        public string Name { get; set; } = string.Empty;
        public string? ActivityCode { get; set; }
        public string? Description { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public int? RequiredSkillLevelId { get; set; }
        public int? ExecutionLevelId { get; set; }
        public int? CrewSize { get; set; }
        public int SortOrder { get; set; }

        // Classification
        public int? ActivityTypeId { get; set; }
        public int? TaskTypeId { get; set; }
        public int? CriticalityId { get; set; }

        // Trigger
        public int? TriggerTypeId { get; set; }
        public int? IntervalHours { get; set; }
        public int? IntervalDays { get; set; }
        public int? IntervalMonths { get; set; }
        public int? IntervalCycles { get; set; }
        public string? ConditionCriteria { get; set; }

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
        public int? RiskLevelId { get; set; }
        public string? HSENotes { get; set; }

        // Tools & Equipment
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

        // Navigation names (for response only)
        public string? ActivityTypeName { get; set; }
        public string? TaskTypeName { get; set; }
        public string? CriticalityName { get; set; }
        public string? TriggerTypeName { get; set; }
        public string? RiskLevelName { get; set; }
        public string? SourceActivityName { get; set; }
        public string? SourceLevel { get; set; }
    }
}
