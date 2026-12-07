using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityResultDto : BaseDto
    {
        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityTitle { get; set; }

        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetTitle { get; set; }

        public AssetStatus? PreviousStatusValue { get; set; }
        public string? PreviousStatusName { get; set; }

        public AssetStatus? NewStatusValue { get; set; }
        public string? NewStatusName { get; set; }

        public MaintenanceSourceType SourceType { get; set; }
        public string? SourceTypeName { get; set; }
        public int? SourceId { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }

        public MaintenanceResultStatus ResultStatus { get; set; }
        public string? ResultStatusName { get; set; }

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }

        public int? PerformedById { get; set; }
        public string? PerformedByName { get; set; }

        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public DateTime? VerifiedAt { get; set; }

        public decimal? TotalCost { get; set; }

        public List<MaintenancePartUsageDto> PartUsages { get; set; } = new();
        public List<MaintenancePersonnelUsageDto> PersonnelUsages { get; set; } = new();
        public List<MaintenanceChecklistResultDto> ChecklistResults { get; set; } = new();
    }

    public class MaintenanceActivityResultListDto : BaseDto
    {
        public string? MaintenanceActivityTitle { get; set; }
        public string? AssetNumber { get; set; }
        public MaintenanceResultStatus ResultStatus { get; set; }
        public string? ResultStatusName { get; set; }
        public DateTime? StartTime { get; set; }
        public int? DurationMinutes { get; set; }
        public string? PerformedByName { get; set; }
        public decimal? TotalCost { get; set; }
    }

    public class MaintenanceActivityResultCreateDto
    {
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }

        public AssetStatus? NewAssetStatus { get; set; }
        public string? AssetStatusRemarks { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }

        public MaintenanceResultStatus ResultStatus { get; set; } = MaintenanceResultStatus.Success;

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }

        public bool IsPerformed { get; set; }
        public int? PerformedById { get; set; }
        public int? VerifiedById { get; set; }

        public List<MaintenancePartUsageCreateDto> PartUsages { get; set; } = new();
        public List<MaintenancePersonnelUsageCreateDto> PersonnelUsages { get; set; } = new();
        public List<MaintenanceChecklistResultCreateDto> ChecklistResults { get; set; } = new();
    }

    public class MaintenancePartUsageDto : BaseDto
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        public int CatalogId { get; set; }
        public string? CatalogCode { get; set; }
        public string? CatalogTitle { get; set; }

        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost => UnitCost.HasValue ? Quantity * UnitCost.Value : null;

        public string? BatchNumber { get; set; }
        public int? SerialAssetId { get; set; }
        public string? SerialNumber { get; set; }

        public int? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public string? Remarks { get; set; }
    }

    public class MaintenancePartUsageCreateDto
    {
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? BatchNumber { get; set; }
        public int? SerialAssetId { get; set; }
        public int? WarehouseId { get; set; }
        public string? Remarks { get; set; }
    }

    public class MaintenancePersonnelUsageDto : BaseDto
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }

        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? PeopleFullName { get; set; }

        public int? RoleId { get; set; }
        public string? RoleName { get; set; }

        public decimal? HoursWorked { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? HourlyRate { get; set; }
        public decimal? TotalCost => (HoursWorked + (OvertimeHours ?? 0)) * (HourlyRate ?? 0);

        public string? Notes { get; set; }
    }

    public class MaintenancePersonnelUsageCreateDto
    {
        public int UserId { get; set; }
        public int? RoleId { get; set; }
        public decimal? HoursWorked { get; set; }
        public decimal? OvertimeHours { get; set; }
        public decimal? HourlyRate { get; set; }
        public string? Notes { get; set; }
    }

}

