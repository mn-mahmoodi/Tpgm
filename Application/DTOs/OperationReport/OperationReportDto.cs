using Application.DTOs.Asset;
using Application.DTOs.Maintenance;

namespace Application.DTOs.OperationReport
{
    // ===== Output DTOs (inherit BaseDto for response) =====
    public class OperationReportDto : BaseDto
    {
        public int? ReportTypeId { get; set; }
        public string? ReportTypeName { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int ShiftId { get; set; }
        public string? ShiftName { get; set; }
        public int? ShiftTypeId { get; set; }
        public string? ShiftTypeName { get; set; }
        public int ShiftEngineerId { get; set; }
        public string? ShiftEngineerName { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = "";
        public string? NextShiftRemarks { get; set; }
        public string? Summary { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }

        public List<OperationReportItemDto> ReportItems { get; set; } = new();
        public List<OperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<AssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class OperationReportItemDto : BaseDto
    {
        public int UnitNumber { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? FloorNumber { get; set; }
        public string? GeneralNote { get; set; }

        public List<OperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<AssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class OperationReportListDto : BaseDto<int>
    {
        public int ShiftId { get; set; }
        public int? ShiftTypeId { get; set; }
        public int ShiftEngineerId { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextShiftRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? ShiftTypeName { get; set; }
        public string? ShiftName { get; set; }
        public string? ShiftEngineerName { get; set; }
        public string? ShiftTitle { get; set; }
        public string? ShiftTypeTitle { get; set; }
        public string? ShiftFullTitle { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
    }

    public class GlobalOperationVisitDto : BaseDto<int>
    {
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int VisitTypeId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
        public string? VisitTypeName { get; set; }
    }

    public class EquipmentStatusDto : BaseDto<int>
    {
        public int OperationReportId { get; set; }
        public int? OperationReportItemId { get; set; }
        public int AssetId { get; set; }
        public int EquipmentStatusId { get; set; }
        public string? Remarks { get; set; }
        public string? AssetName { get; set; }
        public string? AssetNumber { get; set; }
        public string? EquipmentStatusName { get; set; }
    }

    public class OperationVisitDto : BaseDto<int>
    {
        public int OperationReportItemId { get; set; }
        public int VisitTypeId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
        public string? VisitTypeName { get; set; }
    }

    // ========================================
    // کلاس‌های پایه
    // ========================================

    public abstract class OperationReportBaseDto
    {
        public int ShiftId { get; set; }
        public int? ShiftTypeId { get; set; }
        public int ShiftEngineerId { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextShiftRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public int? MealCount { get; set; }
        public string? OutsideCalls { get; set; }
    }

    public abstract class OperationReportItemBaseDto
    {
        public int UnitNumber { get; set; }
        public decimal ProductionMW { get; set; }
        public int FuelTypeId { get; set; }
        public bool IsCommonSteamActive { get; set; }
        public bool SootBlowerFurnaceDone { get; set; }
        public bool SootBlowerAirHeaterDone { get; set; }
        public string? SootBlowerNote { get; set; }
        public string? GeneralNote { get; set; }
    }

    public abstract class EquipmentStatusBaseDto
    {
        public int AssetId { get; set; }
        public int EquipmentStatusId { get; set; }
        public string? Remarks { get; set; }
    }

    public abstract class OperationVisitBaseDto
    {
        public int VisitTypeId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
    }

    // ========================================
    // DTOهای Create (کمکی)
    // ========================================

    public class CreateEquipmentStatusDto : EquipmentStatusBaseDto { }

    public class CreateOperationVisitDto : OperationVisitBaseDto { }

    // ========================================
    // DTOهای Update
    // ========================================

    public class UpdateOperationReportDto : OperationReportBaseDto
    {
        public int? ReportTypeId { get; set; }
        public List<UpdateOperationReportItemDto> ReportItems { get; set; } = new();
        public List<UpdateEquipmentStatusDto> GlobalEquipmentStatuses { get; set; } = new();
        public List<UpdateOperationVisitDto> GlobalOperationVisits { get; set; } = new();
        public List<CreateOperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<CreateMaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<CreateAssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class UpdateOperationReportItemDto : OperationReportItemBaseDto
    {
        public int Id { get; set; }
        public List<UpdateEquipmentStatusDto> EquipmentStatuses { get; set; } = new();
        public List<UpdateOperationVisitDto> OperationVisits { get; set; } = new();
        public List<CreateOperationReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<CreateMaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<CreateAssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class UpdateEquipmentStatusDto : EquipmentStatusBaseDto
    {
        public int Id { get; set; }
    }

    public class UpdateOperationVisitDto : OperationVisitBaseDto
    {
        public int Id { get; set; }
    }

    public class OperationReportApproveDto
    {
        public bool IsApproved { get; set; }
        public string? Summary { get; set; }
    }
}
