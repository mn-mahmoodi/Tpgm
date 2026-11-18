using Application.DTOs.Asset;
using Application.DTOs.Checklist;
using Application.DTOs.Maintenance;
using Core.Entities.ActivityReport;

namespace Application.DTOs.ActivityReport
{
    // ===== Output DTOs (inherit BaseDto for response) =====
    public class ActivityReportDto : BaseDto
    {
        public int ReportTypeId { get; set; }
        public string ReportTypeTitle { get; set; }
        public int OwnerOrgUnitId { get; set; }
        public String OwnerOrgUnitName { get; set; }

        public int CreatedById { get; set; }
        public string CreatedByName { get; set; }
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
        public int ScopeId { get; set; }
        public string ScopeTitle { get; set; }
        public string? GeneralNote { get; set; }

        public List<ActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
        public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
        public List<AssetStatusDto> AssetStatuses { get; set; } = new();
    }

    public class ActivityReportListDto : BaseDto<int>
    {
        public int OwnerOrgUnitId { get; set; }
        public String OwnerOrgUnitName { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; }
        public ShiftType? ShiftType { get; set; }
        public String? ShiftTypeTitle { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextReportRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }

        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
    }

    // ========================================
    // DTOهای Update
    // ========================================
    public class ModifyActivityReportDto 
    {
        public int Id { get; set; }
        public int ReportTypeId { get; set; }
        public int OwnerOrgUnitId { get; set; }
        public ShiftType? ShiftType { get; set; }
        public DateTime ReportDate { get; set; }
        public string WorkReport { get; set; } = string.Empty;
        public string NextReportRemarks { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public List<ModifyActivityReportItemDto> ReportItems { get; set; } = new();
        public List<ModifyActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class ModifyActivityReportItemDto 
    {
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public string? GeneralNote { get; set; }
        public List<ModifyActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class ActivityReportApproveDto
    {
        public bool IsApproved { get; set; }
        public string? Summary { get; set; }
    }

}
