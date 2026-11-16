using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Common
{
    public class OrganizationUnitDto : BaseDto<int>
    {
        [Required, MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public int? ParentId { get; set; }
        public string? ParentName { get; set; } // برای نمایش

        public string Path { get; set; } = "/";
        public int Depth { get; set; }

        public int? ManagerUserId { get; set; }
        public string? ManagerName { get; set; } // برای نمایش

        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; } // برای نمایش

        public bool IsActive { get; set; } = true;

        // برای ساختار درختی
        public List<OrganizationUnitDto> Children { get; set; } = new();
    }
}