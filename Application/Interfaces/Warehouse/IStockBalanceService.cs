using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IStockBalanceService : IService<InventoryBalanceEntity, StockBalanceDto, StockBalanceDto, int>
    {
        Task<IEnumerable<StockBalanceDto>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<StockBalanceDto>> GetByCatalogItemAsync(int catalogItemId);
        Task<StockBalanceDto?> GetBalanceAsync(int catalogItemId, int warehouseId, int? storageLocationId = null);
        Task<decimal> GetTotalQuantityAsync(int catalogItemId);
        Task<IEnumerable<StockBalanceDto>> GetLowStockAsync();
        Task<IEnumerable<StockBalanceDto>> GetExpiringAsync(int daysAhead = 30);
    }
}

