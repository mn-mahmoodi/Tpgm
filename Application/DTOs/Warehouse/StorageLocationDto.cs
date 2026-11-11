using Core.Entities;
using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class StorageLocationDto : BaseDto<int>
    {
        public int WarehouseId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Aisle { get; set; }
        public string? Rack { get; set; }
        public string? Shelf { get; set; }
        public string? Bin { get; set; }
        public decimal Capacity { get; set; }
        public decimal UsedCapacity { get; set; }
        public decimal AvailableCapacity { get; set; }

        // ⭐ enum
        public LocationType LocationType { get; set; }
        public string? LocationTypeName { get; set; }

        public bool IsActive { get; set; } = true;
        public string? WarehouseName { get; set; }
    }
}

