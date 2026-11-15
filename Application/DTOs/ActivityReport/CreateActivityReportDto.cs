using Core.Entities.ActivityReport;

namespace Application.DTOs.ActivityReport
{
    public class CreateActivityReportDto
    {
        public int? ReportTypeId { get; set; }
        public ShiftType? ShiftType { get; set; }

        public int OwnerOrgUnitId { get; set; }
        public string ReportDate { get; set; } = "";
        public string WorkReport { get; set; } = "";
        public string? NextReportRemarks { get; set; }
        public string? Summary { get; set; }

        public List<CreateActivityReportItemDto> ReportItems { get; set; } = new();
        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

    public class CreateActivityReportItemDto
    {
        public string? GeneralNote { get; set; }

        public List<CreateActivityReportAttributeValueDto> AttributeValues { get; set; } = new();
    }

}
