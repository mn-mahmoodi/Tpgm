using Core.Entities;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceRequirementDto : BaseDto
    {
        public int MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }

        public int RequirementTypeId { get; set; }
        public string? RequirementTypeName { get; set; }

        public PermitType? PermitType { get; set; }
        public string? PermitTypeName { get; set; }

        public HSEClearanceType? HSEClearanceType { get; set; }
        public string? HSEClearanceTypeName { get; set; }

        public bool IsMandatory { get; set; }
        public string? Condition { get; set; }

        public int? ValidityHours { get; set; }
        public int? DefaultExpiryHours { get; set; }

        public bool RequiresGasTest { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }

        public RiskLevel? RiskLevel { get; set; }
        public string? RiskLevelName { get; set; }

        public string? Notes { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
    }

    public class MaintenanceRequirementCreateDto
    {
        public int MaintenanceActivityId { get; set; }
        public int RequirementTypeId { get; set; }

        public PermitType? PermitType { get; set; }
        public HSEClearanceType? HSEClearanceType { get; set; }

        public bool IsMandatory { get; set; } = true;
        public string? Condition { get; set; }

        public int? ValidityHours { get; set; }
        public int? DefaultExpiryHours { get; set; }

        public bool RequiresGasTest { get; set; }
        public bool RequiresFireWatch { get; set; }
        public bool RequiresStandbyPerson { get; set; }
        public bool RequiresRescuePlan { get; set; }
        public bool RequiresJSA { get; set; }

        public RiskLevel? RiskLevel { get; set; }
        public string? Notes { get; set; }
        public int Priority { get; set; } = 0;
    }
}
