using Application.DTOs.Asset;
using Application.DTOs.Checklist;
using Application.DTOs.Maintenance;
using Core.Entities.ActivityReport;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ActivityReport
{
    namespace Application.DTOs.ActivityReport
    {
        public class ActivityReportDto : BaseDto
        {
            public int ReportTypeId { get; set; }
            public string ReportTypeTitle { get; set; } = string.Empty;
            public string? ReportTypeKey { get; set; }

            public int OwnerOrgUnitId { get; set; }
            public string OwnerOrgUnitName { get; set; } = string.Empty;

            public ShiftType? ShiftType { get; set; }
            public string? ShiftTypeName { get; set; }

            public DateTime ReportDate { get; set; }

            public string WorkReport { get; set; } = string.Empty;
            public string NextReportRemarks { get; set; } = string.Empty;
            public string? Summary { get; set; }

            public bool IsApproved { get; set; }
            public DateTime? ApprovedDate { get; set; }
            public int? ApprovedById { get; set; }
            public string? ApprovedByName { get; set; }

            public string? CreatedByName { get; set; }

            // مقادیر پویا
            public List<ActivityReportAttributeValueDto> AttributeValues { get; set; } = new();

            // نتایج جانبی (برای نمایش یکپارچه)
            public List<MaintenanceActivityResultDto> ActivityResults { get; set; } = new();
            public List<AssetStatusHistoryDto> AssetStatuses { get; set; } = new();
        }

        public class ActivityReportListDto : BaseDto
        {
            public int ReportTypeId { get; set; }
            public string ReportTypeTitle { get; set; } = string.Empty;

            public int OwnerOrgUnitId { get; set; }
            public string OwnerOrgUnitName { get; set; } = string.Empty;

            public ShiftType? ShiftType { get; set; }
            public string? ShiftTypeName { get; set; }

            public DateTime ReportDate { get; set; }
            public string? Summary { get; set; }

            public bool IsApproved { get; set; }
            public string? ApprovedByName { get; set; }
            public string? CreatedByName { get; set; }
        }

        public class ActivityReportCreateDto
        {
            public int ReportTypeId { get; set; }
            public int OwnerOrgUnitId { get; set; }
            public ShiftType? ShiftType { get; set; }
            public DateTime ReportDate { get; set; } = DateTime.UtcNow;

            public string WorkReport { get; set; } = string.Empty;
            public string NextReportRemarks { get; set; } = string.Empty;
            public string? Summary { get; set; }

            public List<ActivityReportAttributeValueCreateDto> AttributeValues { get; set; } = new();
        }

        public class ActivityReportUpdateDto
        {
            public ShiftType? ShiftType { get; set; }
            public DateTime ReportDate { get; set; }

            public string WorkReport { get; set; } = string.Empty;
            public string NextReportRemarks { get; set; } = string.Empty;
            public string? Summary { get; set; }

            public List<ActivityReportAttributeValueUpdateDto> AttributeValues { get; set; } = new();
        }

        public class ActivityReportApproveDto
        {
            public bool IsApproved { get; set; }
            public string? Summary { get; set; }
        }
    }

}
