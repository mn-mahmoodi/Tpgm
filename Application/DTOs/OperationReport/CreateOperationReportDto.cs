using Application.DTOs.Maintenance;
using Application.DTOs.Asset;

namespace Application.DTOs.OperationReport
{
    public class CreateOperationReportDto
    {
        public int? ReportTypeId { get; set; }
        public int? DepartmentId { get; set; }
        public int ShiftId { get; set; }
        public int? ShiftTypeId { get; set; }
        public int ShiftEngineerId { get; set; }
        public string ReportDate { get; set; } = "";
        public string WorkReport { get; set; } = "";
        public string? NextShiftRemarks { get; set; }
        public string? Summary { get; set; }

        public List<CreateOperationReportItemDto> ReportItems { get; set; } = new();
        public List<CreateOperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<CreateMaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<CreateAssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class CreateOperationReportItemDto
    {
        public int UnitNumber { get; set; }
        public int? DepartmentId { get; set; }
        public int? FloorNumber { get; set; }
        public string? GeneralNote { get; set; }

        public List<CreateOperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<CreateMaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<CreateAssetStatusDto> AssetStatuses { get; set; } = new();
    }
}
