using Core.Entities;
using Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<MaintenanceActivityAssignmentDto>? Assignments { get; set; }

        public MaintenanceActivityType? Type { get; set; }
        public string? TypeName { get; set; }

        public int? EstimatedDurationMinutes { get; set; }
        public SkillLevel? RequiredSkillLevel { get; set; }
        public string? RequiredSkillLevelName { get; set; }

        public MaintenanceExecutionLevel? ExecutionLevel { get; set; }
        public string? ExecutionLevelName { get; set; }

        public MaintenanceCriticality? Criticality { get; set; }
        public string? CriticalityName { get; set; }

        public MaintenanceTriggerType? TriggerType { get; set; }
        public string? TriggerTypeName { get; set; }

        public int? IntervalHours { get; set; }
        public int? IntervalDays { get; set; }
        public int? IntervalMonths { get; set; }
        public int? IntervalCycles { get; set; }

        public string? RequiredTools { get; set; }
        public string? RequiredPPE { get; set; }
        public string? ProcedureSteps { get; set; }
        public string? AcceptanceCriteria { get; set; }

        public bool IsActive { get; set; }
    }

    public class MaintenanceActivityListDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public MaintenanceActivityType? Type { get; set; }
        public string? TypeName { get; set; }
        public MaintenanceCriticality? Criticality { get; set; }
        public string? CriticalityName { get; set; }
        public bool IsActive { get; set; }
    }

    public class MaintenanceActivityCreateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Code { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public List<MaintenanceActivityAssignmentDto>? Assignments { get; set; }
        public MaintenanceActivityType? Type { get; set; }
        public int? EstimatedDurationMinutes { get; set; }
        public SkillLevel? RequiredSkillLevel { get; set; }
        public MaintenanceExecutionLevel? ExecutionLevel { get; set; }
        public MaintenanceCriticality? Criticality { get; set; }
        public MaintenanceTriggerType? TriggerType { get; set; }
        public int? IntervalHours { get; set; }
        public int? IntervalDays { get; set; }
        public string? ProcedureSteps { get; set; }
        public string? AcceptanceCriteria { get; set; }
    }

    public class MaintenanceEventTypeDto : BaseDto<int>
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<MaintenanceActivityAssignmentDto>? Assignments { get; set; }
        public bool IsActive { get; set; }
    }
}
