namespace Application.DTOs
{
    // ===== Output DTOs (inherit BaseDto for response) =====
    public class OperationReportDto : BaseDto<int>
    {
        public int ShiftTypeId { get; set; }
        public int ShiftEngineerId { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextShiftRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? ShiftTypeName { get; set; }
        public string? ShiftEngineerName { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public List<OperationReportItemDto> ReportItems { get; set; } = new();
        public List<EquipmentStatusDto> GlobalEquipmentStatuses { get; set; } = new();
    }

    public class OperationReportItemDto : BaseDto<int>
    {
        public int OperationReportId { get; set; }
        public int UnitNumber { get; set; }
        public decimal ProductionMW { get; set; }
        public int FuelTypeId { get; set; }
        public bool IsCommonSteamActive { get; set; }
        public bool SootBlowerFurnaceDone { get; set; }
        public bool SootBlowerAirHeaterDone { get; set; }
        public string? SootBlowerNote { get; set; }
        public string? GeneralNote { get; set; }
        public string? FuelTypeName { get; set; }
        public List<EquipmentStatusDto> EquipmentStatuses { get; set; } = new();
        public List<OperationVisitDto> OperationVisits { get; set; } = new();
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

    // ===== Input DTOs (no BaseDto — client sends only business fields) =====
    public class CreateOperationReportDto
    {
        public int ShiftTypeId { get; set; }
        public int ShiftEngineerId { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextShiftRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public List<CreateOperationReportItemDto> ReportItems { get; set; } = new();
        public List<CreateEquipmentStatusDto> GlobalEquipmentStatuses { get; set; } = new();
    }

    public class CreateOperationReportItemDto
    {
        public int UnitNumber { get; set; }
        public decimal ProductionMW { get; set; }
        public int FuelTypeId { get; set; }
        public bool IsCommonSteamActive { get; set; }
        public bool SootBlowerFurnaceDone { get; set; }
        public bool SootBlowerAirHeaterDone { get; set; }
        public string? SootBlowerNote { get; set; }
        public string? GeneralNote { get; set; }
        public List<CreateEquipmentStatusDto> EquipmentStatuses { get; set; } = new();
        public List<CreateOperationVisitDto> OperationVisits { get; set; } = new();
    }

    public class CreateEquipmentStatusDto
    {
        public int AssetId { get; set; }
        public int EquipmentStatusId { get; set; }
        public string? Remarks { get; set; }
    }

    public class CreateOperationVisitDto
    {
        public int VisitTypeId { get; set; }
        public bool IsPerformed { get; set; }
        public string? Note { get; set; }
    }

    public class OperationReportApproveDto
    {
        public bool IsApproved { get; set; }
        public string? Summary { get; set; }
    }
}
