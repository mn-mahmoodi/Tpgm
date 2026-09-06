using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class StorageLocationService : BaseService<LocationEntity, StorageLocationDto, StorageLocationDto, int>, IStorageLocationService
    {
        public StorageLocationService(
            IRepository<LocationEntity, int> repository,
            IMapper mapper,
            ILogger<StorageLocationService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<StorageLocationDto>> GetByWarehouseAsync(int warehouseId)
        {
            var locations = await _repository.Query()
                .Where(l => l.WarehouseId == warehouseId)
                .Include(l => l.Warehouse)
                .OrderBy(l => l.Code)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StorageLocationDto>>(locations);
        }

        public async Task<IEnumerable<StorageLocationDto>> GetAvailableLocationsAsync(int warehouseId)
        {
            var locations = await _repository.Query()
                .Where(l => l.WarehouseId == warehouseId && l.IsActive && l.UsedCapacity < l.Capacity)
                .Include(l => l.Warehouse)
                .OrderBy(l => l.Code)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StorageLocationDto>>(locations);
        }

        public async Task<StorageLocationDto?> GetByCodeAsync(string code)
        {
            var location = await _repository.Query()
                .Include(l => l.Warehouse)
                .FirstOrDefaultAsync(l => l.Code == code);
            
            return location != null ? _mapper.Map<StorageLocationDto>(location) : null;
        }
    }
}

