using Core.Entities.ActivityReport;

namespace Application.DTOs.ActivityReport
{
    public class CreateActivityReportDto
    {
        public int? ReportTypeId { get; set; }
        public int? DepartmentId { get; set; }

        // ⭐ enum
        public int ShiftId { get; set; }
        public ShiftType? ShiftType { get; set; }

        public int ShiftEngineerId { get; set; }
        public string ReportDate { get; set; } = "";
        public string WorkReport { get; set; } = "";
        public string? NextShiftRemarks { get; set; }
        public string? Summary { get; set; }

        public List<CreateActivityReportItemDto> ReportItems { get; set; } = new();
        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class CreateActivityReportItemDto
    {
        public int UnitNumber { get; set; }
        public int? DepartmentId { get; set; }
        public int? FloorNumber { get; set; }
        public string? GeneralNote { get; set; }

        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

}
