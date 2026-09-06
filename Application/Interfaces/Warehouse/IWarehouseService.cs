using Application.DTOs.Warehouse;
using Core.Interfaces;
using Core.Enums;
using Core.Entities;

namespace Application.Interfaces.Warehouse;

public interface IWarehouseService : IService<WarehouseEntity, WarehouseDto, WarehouseDto, int>
{
    Task<IEnumerable<WarehouseDto>> GetActiveWarehousesAsync();
    Task<IEnumerable<WarehouseDto>> GetByTypeAsync(WarehouseType warehouseType);
}
