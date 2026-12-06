using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ActivityReport
{
    public class ActivityReportTypeDto : BaseDto
    {
        public string TypeKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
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

    public class ActivityReportTypeListDto : BaseDto
    {
        public string TypeKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public string? DepartmentName { get; set; }
        public bool RequiresApproval { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class ActivityReportTypeCreateDto
    {
        [Required, MaxLength(100)]
        public string TypeKey { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        public int? DepartmentId { get; set; }
        public bool RequiresApproval { get; set; } = true;
        public int? PermissionId { get; set; }
        public int DisplayOrder { get; set; } = 0;
    }

    public class ActivityReportTypeUpdateDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Icon { get; set; }

        public int? DepartmentId { get; set; }
        public bool RequiresApproval { get; set; }
        public int? PermissionId { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
    }

}
