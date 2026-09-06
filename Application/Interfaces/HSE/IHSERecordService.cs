using Application.DTOs.HSE;
using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Interfaces.HSE;

public interface IHSERecordService : IService<HSERecordEntity, HSERecordDto, HSERecordDto, int>
{
    Task<IEnumerable<WarehouseDto>> GetActiveWarehousesAsync();
    Task<IEnumerable<WarehouseDto>> GetByTypeAsync(WarehouseType warehouseType);
}
