using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse;

public class WarehouseService : BaseService<WarehouseEntity, WarehouseDto, WarehouseDto, int>, IWarehouseService
{
    public WarehouseService(
        IRepository<WarehouseEntity, int> repository,
        IMapper mapper,
        ILogger<BaseService<WarehouseEntity, WarehouseDto, WarehouseDto, int>> logger)
        : base(repository, mapper, logger)
    {
    }

    public async Task<IEnumerable<WarehouseDto>> GetActiveWarehousesAsync()
    {
        var warehouses = await _repository.Query()
            .Where(w => w.IsActive && !w.IsDeleted)
            .ToListAsync();
            
        return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
    }

    public async Task<IEnumerable<WarehouseDto>> GetByTypeAsync(WarehouseType warehouseType)
    {
        var warehouses = await _repository.Query()
            .Where(w => w.WarehouseTypeId == (int)warehouseType && !w.IsDeleted)
            .ToListAsync();
            
        return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
    }
}
