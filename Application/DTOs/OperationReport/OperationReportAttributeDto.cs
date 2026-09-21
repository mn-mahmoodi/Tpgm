using Application.DTOs.Common;

namespace Application.DTOs.OperationReport
{
    public class OperationReportAttributeDto : BaseDto<int>
    {
        public int RequirementTypeId { get; set; }
        public int? AssetId { get; set; }
        public int? VisitTypeId { get; set; }   // SystemEnumTypes.VisitType
        public int? UnitNumber { get; set; }
        public int? AllowedStatusId { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public string? Remarks { get; set; }

        // Navigation (for response)
        public string? RequirementTypeName { get; set; }
        public string? AssetNumber { get; set; }
        public string? AssetName { get; set; }
        public string? AllowedStatusName { get; set; }
        public string? VisitTypeName { get; set; }
        public int? CurrentStatusId { get; set; }
        public List<SystemEnumDto>? AllowedStatusOptions { get; set; }
    }
}