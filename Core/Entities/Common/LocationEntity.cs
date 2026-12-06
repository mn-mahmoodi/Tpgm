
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
        Zone = 260,

        [EnumMeta("راهرو")]
        Aisle = 261,

        [EnumMeta("قفسه")]
        Rack = 262,

        [EnumMeta("شلف")]
        Shelf = 263,

        [EnumMeta("جایگاه")]
        Bin = 264,

        [EnumMeta("کف")]
        Floor = 265
    }

}