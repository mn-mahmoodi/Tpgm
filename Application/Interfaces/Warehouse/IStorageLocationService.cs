using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IStorageLocationService : IService<LocationEntity, StorageLocationDto, StorageLocationDto, int>
    {
        Task<IEnumerable<StorageLocationDto>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<StorageLocationDto>> GetAvailableLocationsAsync(int warehouseId);
        Task<StorageLocationDto?> GetByCodeAsync(string code);
    }
}

