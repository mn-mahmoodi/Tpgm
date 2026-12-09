
using Core.Enums;

namespace Core.Entities
{
    public class LocationEntity : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public LocationType Type { get; set; } = LocationType.Zone;

        public int? WarehouseId { get; set; }
        public int? ParentId { get; set; }

        public string? Metadata { get; set; }                     // مختصات، نقشه و ...

        public bool IsActive { get; set; } = true;
        public decimal? Capacity { get; set; }
        public decimal? UsedCapacity { get; set; }

        // روابط
        public virtual WarehouseEntity? Warehouse { get; set; }
        public virtual LocationEntity? Parent { get; set; }
        public virtual ICollection<LocationEntity> ChildLocations { get; set; } = new List<LocationEntity>();
        public virtual ICollection<AssetEntity> Assets { get; set; } = new List<AssetEntity>();
        public virtual ICollection<InventoryBalanceEntity> InventoryBalances { get; set; } = new List<InventoryBalanceEntity>();
    }

    public enum LocationType : short
    {
        [EnumMeta("منطقه")]
        Zone = 1160,

        [EnumMeta("راهرو")]
        Aisle = 1161,

        [EnumMeta("قفسه")]
        Rack = 1162,

        [EnumMeta("شلف")]
        Shelf = 1163,

        [EnumMeta("جایگاه")]
        Bin = 1164,

        [EnumMeta("کف")]
        Floor = 1165
    }

}