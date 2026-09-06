using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse
{
    [Route("api/stock-balances")]
    public class StockBalancesController : BaseController<InventoryBalanceEntity, StockBalanceDto, StockBalanceDto, int>
    {
        private readonly IStockBalanceService _stockBalanceService;

        public StockBalancesController(
            IStockBalanceService service,
            ILogger<StockBalancesController> logger)
            : base(service, logger)
        {
            _stockBalanceService = service;
        }

        [HttpGet("by-warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetByWarehouse(int warehouseId)
        {
            var result = await _stockBalanceService.GetByWarehouseAsync(warehouseId);
            return Ok(result);
        }

        [HttpGet("by-catalog-item/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetByCatalogItem(int catalogItemId)
        {
            var result = await _stockBalanceService.GetByCatalogItemAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("balance")]
        public async Task<ActionResult<StockBalanceDto>> GetBalance([FromQuery] int catalogItemId, [FromQuery] int warehouseId, [FromQuery] int? storageLocationId = null)
        {
            var result = await _stockBalanceService.GetBalanceAsync(catalogItemId, warehouseId, storageLocationId);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("total-quantity/{catalogItemId}")]
        public async Task<ActionResult<decimal>> GetTotalQuantity(int catalogItemId)
        {
            var result = await _stockBalanceService.GetTotalQuantityAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetLowStock()
        {
            var result = await _stockBalanceService.GetLowStockAsync();
            return Ok(result);
        }

        [HttpGet("expiring")]
        public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetExpiring([FromQuery] int daysAhead = 30)
        {
            var result = await _stockBalanceService.GetExpiringAsync(daysAhead);
            return Ok(result);
        }
    }
}

