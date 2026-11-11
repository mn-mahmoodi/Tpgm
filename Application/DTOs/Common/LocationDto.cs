using Core.Entities;

namespace Application.DTOs.Common
{
    public class LocationDto : BaseDto<int>
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // ⭐ enum جایگزین TypeId
        public LocationType Type { get; set; } = LocationType.Zone;

        public int? WarehouseId { get; set; }
        public int? ParentId { get; set; }
        public string? Metadata { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal? Capacity { get; set; }
        public decimal? UsedCapacity { get; set; }
    }

}

