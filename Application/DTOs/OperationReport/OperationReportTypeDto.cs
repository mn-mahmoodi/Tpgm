using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.OperationReport
{
    public class OperationReportTypeDto : BaseDto
    {
        public string TypeKey { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public bool RequiresApproval { get; set; }
        public int? PermissionId { get; set; }
        public string? PermissionName { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateOperationReportTypeDto
    {
        [Required, MaxLength(100)]
        public string TypeKey { get; set; } = "";

        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        public int? DepartmentId { get; set; }
        public bool RequiresApproval { get; set; } = true;
        public int? PermissionId { get; set; }
        public int DisplayOrder { get; set; }
    }
}
