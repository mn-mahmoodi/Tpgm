using Core.Enums;

namespace Application.DTOs.Warehouse
{
    public class StorageLocationDto : BaseDto
    {
        public int WarehouseId { get; set; }
        public string? WarehouseName { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        //public StorageLocationType LocationType { get; set; }
        public string? LocationTypeName { get; set; }
        public int? ParentLocationId { get; set; }
        public string? ParentLocationName { get; set; }
        public string? Zone { get; set; }
        public string? Aisle { get; set; }
        public string? Rack { get; set; }
        public string? Shelf { get; set; }
        public string? Position { get; set; }
        public decimal? MaxWeight { get; set; }
        public decimal? MaxVolume { get; set; }
        public bool AllowMixedItems { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public int CurrentItemCount { get; set; }
        public decimal CurrentWeight { get; set; }
    }

    public class StorageLocationListDto : BaseDto
    {
        public string? WarehouseName { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        //public StorageLocationType LocationType { get; set; }
        public string? LocationTypeName { get; set; }
        public string? FullAddress { get; set; }
        public int CurrentItemCount { get; set; }
        public bool IsActive { get; set; }
    }

    public class StorageLocationCreateDto
    {
        public int WarehouseId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        //public StorageLocationType LocationType { get; set; }
        public int? ParentLocationId { get; set; }
        public string? Zone { get; set; }
        public string? Aisle { get; set; }
        public string? Rack { get; set; }
        public string? Shelf { get; set; }
        public string? Position { get; set; }
        public decimal? MaxWeight { get; set; }
        public decimal? MaxVolume { get; set; }
        public bool AllowMixedItems { get; set; }
        public string? Description { get; set; }
    }

    public class StorageLocationUpdateDto
    {
        public string LocationName { get; set; } = string.Empty;
        //public StorageLocationType LocationType { get; set; }
        public int? ParentLocationId { get; set; }
        public string? Zone { get; set; }
        public string? Aisle { get; set; }
        public string? Rack { get; set; }
        public string? Shelf { get; set; }
        public string? Position { get; set; }
        public decimal? MaxWeight { get; set; }
        public decimal? MaxVolume { get; set; }
        public bool AllowMixedItems { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
    }
}
