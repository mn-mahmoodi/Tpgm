using Application.DTOs.Asset;
using Application.DTOs.Checklist;
using Application.DTOs.Maintenance;
using Core.Entities.ActivityReport;

namespace Application.DTOs.ActivityReport
{
    // ===== Output DTOs (inherit BaseDto for response) =====
    public class ActivityReportDto : BaseDto
    {
        public int? ReportTypeId { get; set; }
        public string? ReportTypeTitle { get; set; }
        public int OwnerOrgUnitId { get; set; }
        public String OwnerOrgUnitName { get; set; }

        public ShiftType? ShiftType { get; set; }
        public string? ShiftTypeTitle { get; set; }

        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = "";
        public string? NextReportRemarks { get; set; }
        public string? Summary { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }

        public List<ActivityReportItemDto> ReportItems { get; set; } = new();
        public List<ActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<AssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class ActivityReportItemDto : BaseDto
    {
        public string? GeneralNote { get; set; }

        public List<ActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<AssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class ActivityReportListDto : BaseDto<int>
    {
        public int OwnerOrgUnitId { get; set; }
        public String OwnerOrgUnitName { get; set; }
        public ShiftType? ShiftType { get; set; }
        public String? ShiftTypeTitle { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextReportRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }

        // نام‌ها (از IEnumLabelProvider)

        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
    }


    public class EquipmentStatusDto : BaseDto<int>
    {
        public int ActivityReportId { get; set; }
        public int? ActivityReportItemId { get; set; }
        public int AssetId { get; set; }
        public int EquipmentStatusId { get; set; }           // FK SystemEnum
        public string? Remarks { get; set; }
        public string? AssetName { get; set; }
        public string? AssetNumber { get; set; }
        public string? EquipmentStatusName { get; set; }
    }

    public class OperationVisitDto : BaseDto<int>
    {
        public int ActivityReportItemId { get; set; }
        public int VisitTypeId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
        public string? VisitTypeName { get; set; }
    }

    // ========================================
    // کلاس‌های پایه
    // ========================================

    public abstract class ActivityReportBaseDto
    {
        public int OwnerOrgUnitId { get; set; }
        public ShiftType? ShiftType { get; set; }
        public int ShiftEngineerId { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextReportRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public int? MealCount { get; set; }
        public string? OutsideCalls { get; set; }
    }

    public abstract class ActivityReportItemBaseDto
    {
        public int UnitNumber { get; set; }
        public decimal ProductionMW { get; set; }
        public int FuelTypeId { get; set; }                  // FK SystemEnum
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

    public class UpdateActivityReportDto : ActivityReportBaseDto
    {
        public int? ReportTypeId { get; set; }
        public List<UpdateActivityReportItemDto> ReportItems { get; set; } = new();
        public List<UpdateEquipmentStatusDto> GlobalEquipmentStatuses { get; set; } = new();
        public List<UpdateOperationVisitDto> GlobalOperationVisits { get; set; } = new();
        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class UpdateActivityReportItemDto : ActivityReportItemBaseDto
    {
        public int Id { get; set; }
        public List<UpdateEquipmentStatusDto> EquipmentStatuses { get; set; } = new();
        public List<UpdateOperationVisitDto> OperationVisits { get; set; } = new();
        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class UpdateEquipmentStatusDto : EquipmentStatusBaseDto { public int Id { get; set; } }
    public class UpdateOperationVisitDto : OperationVisitBaseDto { public int Id { get; set; } }

    public class ActivityReportApproveDto
    {
        public bool IsApproved { get; set; }
        public string? Summary { get; set; }
    }

}
