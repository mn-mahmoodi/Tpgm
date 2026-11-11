using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Maintenance
{
    public class MaintenanceActivityResultDto : BaseDto
    {
        public int? MaintenanceActivityId { get; set; }
        public string? MaintenanceActivityName { get; set; }
        public string? ActivityCode { get; set; }
        public int? AssetId { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetName { get; set; }

        // FK به AssetStatusHistory — still int
        public int? AssetStatusHistoryId { get; set; }

        // ⭐ enum (XxxId حذف شد)
        public AssetStatus? PreviousStatusValue { get; set; }
        public string? PreviousStatusValueName { get; set; }
        public AssetStatus? NewStatusValue { get; set; }
        public string? NewStatusValueName { get; set; }

        public MaintenanceResultSourceType SourceType { get; set; }
        public string? SourceTypeName { get; set; }

        public int? SourceId { get; set; }
        public int? AttributeId { get; set; }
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
    }

    public class MaintenancePartUsageDto : BaseDto
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }
        public int CatalogId { get; set; }
        public string? CatalogName { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? BatchNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? Remarks { get; set; }
    }

    public class MaintenancePersonnelUsageDto : BaseDto
    {
        public int? WorkOrderId { get; set; }
        public int? MaintenanceActivityResultId { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? Role { get; set; }                    // ⚠️ Entity uses RoleId (int) — mapping explicit
        public string? Notes { get; set; }
    }

    public class CreateMaintenanceActivityResultDto
    {
        public bool IsPerformed { get; set; }
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }

        // ⭐ enum (was NewAssetStatusId)
        public AssetStatus? NewAssetStatus { get; set; }
        public string? AssetStatusRemarks { get; set; }

        public MaintenanceResultSourceType SourceType { get; set; } = MaintenanceResultSourceType.ReportActivity;
        public int? SourceId { get; set; }
        public int? AttributeId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationMinutes { get; set; }

        public MaintenanceResultStatus ResultStatus { get; set; } = MaintenanceResultStatus.Success;

        public string? Findings { get; set; }
        public string? Actions { get; set; }
        public string? Recommendations { get; set; }
        public string? Notes { get; set; }
        public int? PerformedById { get; set; }
        public int? VerifiedById { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public decimal? TotalCost { get; set; }

        public List<CreateMaintenancePartUsageDto> PartUsages { get; set; } = new();
        public List<CreateMaintenancePersonnelUsageDto> PersonnelUsages { get; set; } = new();
    }

    public class CreateMaintenancePartUsageDto
    {
        public int CatalogId { get; set; }
        public decimal Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string? BatchNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? Remarks { get; set; }
    }

    public class CreateMaintenancePersonnelUsageDto
    {
        public int UserId { get; set; }
        public decimal? HoursWorked { get; set; }
        public string? Role { get; set; }
        public string? Notes { get; set; }
    }
}

