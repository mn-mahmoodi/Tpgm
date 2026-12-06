using Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Common
{
    public class LocationDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public LocationType Type { get; set; }
        public string? TypeName { get; set; }

        public int? WarehouseId { get; set; }
        public string? WarehouseName { get; set; }

        public int? ParentId { get; set; }
        public string? ParentName { get; set; }

        public decimal? Capacity { get; set; }
        public decimal? UsedCapacity { get; set; }
        public bool IsActive { get; set; }
    }

    public class LocationListDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public LocationType Type { get; set; }
        public string? TypeName { get; set; }
        public string? WarehouseName { get; set; }
        public bool IsActive { get; set; }
    }

    public class LocationCreateDto
    {
        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public LocationType Type { get; set; } = LocationType.Zone;
        public int? WarehouseId { get; set; }
        public int? ParentId { get; set; }
        public decimal? Capacity { get; set; }
    }

}

