using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class StockBalanceService : BaseService<InventoryBalanceEntity, StockBalanceDto, StockBalanceDto, int>, IStockBalanceService
    {
        public StockBalanceService(
            IRepository<InventoryBalanceEntity, int> repository,
            IMapper mapper,
            ILogger<StockBalanceService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<StockBalanceDto>> GetByWarehouseAsync(int warehouseId)
        {
            var balances = await _repository.Query()
                .Where(sb => sb.WarehouseId == warehouseId)
                .Include(sb => sb.Catalog)
                .Include(sb => sb.Warehouse)
                .Include(sb => sb.StorageLocation)
                .OrderBy(sb => sb.Catalog.Code)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockBalanceDto>>(balances);
        }

        public async Task<IEnumerable<StockBalanceDto>> GetByCatalogItemAsync(int catalogItemId)
        {
            var balances = await _repository.Query()
                .Where(sb => sb.CatalogId == catalogItemId)
                .Include(sb => sb.Catalog)
                .Include(sb => sb.Warehouse)
                .Include(sb => sb.StorageLocation)
                .OrderBy(sb => sb.Warehouse.Name)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockBalanceDto>>(balances);
        }

        public async Task<StockBalanceDto?> GetBalanceAsync(int catalogItemId, int warehouseId, int? storageLocationId = null)
        {
            var balance = await _repository.Query()
                .Where(sb => sb.CatalogId == catalogItemId && 
                            sb.WarehouseId == warehouseId && 
                            sb.LocationId == storageLocationId)
                .Include(sb => sb.Catalog)
                .Include(sb => sb.Warehouse)
                .Include(sb => sb.StorageLocation)
                .FirstOrDefaultAsync();
            
            return balance != null ? _mapper.Map<StockBalanceDto>(balance) : null;
        }

        public async Task<decimal> GetTotalQuantityAsync(int catalogItemId)
        {
            return await _repository.Query()
                .Where(sb => sb.CatalogId == catalogItemId)
                .SumAsync(sb => sb.QuantityOnHand - sb.QuantityReserved);
        }

        public async Task<IEnumerable<StockBalanceDto>> GetLowStockAsync()
        {
            var balances = await _repository.Query()
                .Include(sb => sb.Catalog)
                .Include(sb => sb.Warehouse)
                .Where(sb => sb.QuantityOnHand - sb.QuantityReserved <= sb.Catalog.ReorderPoint)
                .OrderBy(sb => sb.Catalog.Code)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockBalanceDto>>(balances);
        }

        public async Task<IEnumerable<StockBalanceDto>> GetExpiringAsync(int daysAhead = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(daysAhead);
            var balances = await _repository.Query()
                .Where(sb => sb.ExpiryDate != null && sb.ExpiryDate <= cutoffDate && sb.QuantityOnHand > 0)
                .Include(sb => sb.Catalog)
                .Include(sb => sb.Warehouse)
                .Include(sb => sb.StorageLocation)
                .OrderBy(sb => sb.ExpiryDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockBalanceDto>>(balances);
        }
    }
}

