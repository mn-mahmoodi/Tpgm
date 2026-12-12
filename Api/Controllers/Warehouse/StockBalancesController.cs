using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/stock-balances")]
[Authorize]
[ApiResultFilter]
public class StockBalancesController : BaseController<InventoryBalanceEntity, StockBalanceDto, StockBalanceDto, int>
{
    private readonly IStockBalanceService _stockBalanceService;

    public StockBalancesController(
        IStockBalanceService stockBalanceService,
        ILogger<StockBalancesController> logger)
        : base(stockBalanceService, logger)
    {
        _stockBalanceService = stockBalanceService;
    }

    /// <summary>
    /// دریافت موجودی یک انبار
    /// </summary>
    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetByWarehouse(int warehouseId)
    {
        var result = await _stockBalanceService.GetByWarehouseAsync(warehouseId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موجودی یک کاتالوگ
    /// </summary>
    [HttpGet("by-catalog-item/{catalogItemId:int}")]
    public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetByCatalogItem(int catalogItemId)
    {
        var result = await _stockBalanceService.GetByCatalogItemAsync(catalogItemId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موجودی براساس کاتالوگ و انبار
    /// </summary>
    [HttpGet("balance")]
    public async Task<ActionResult<StockBalanceDto>> GetBalance(
        [FromQuery] int catalogItemId,
        [FromQuery] int warehouseId,
        [FromQuery] int? storageLocationId = null)
    {
        var result = await _stockBalanceService.GetBalanceAsync(
            catalogItemId,
            warehouseId,
            storageLocationId);
        
        if (result == null)
            return NotFound();
        
        return Ok(result);
    }

    /// <summary>
    /// دریافت کل موجودی یک کاتالوگ
    /// </summary>
    [HttpGet("total-quantity/{catalogItemId:int}")]
    public async Task<ActionResult<decimal>> GetTotalQuantity(int catalogItemId)
    {
        var result = await _stockBalanceService.GetTotalQuantityAsync(catalogItemId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موجودی کم‌ذخیره
    /// </summary>
    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetLowStock()
    {
        var result = await _stockBalanceService.GetLowStockAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت موجودی در حال انقضا
    /// </summary>
    [HttpGet("expiring")]
    public async Task<ActionResult<IEnumerable<StockBalanceDto>>> GetExpiring(
        [FromQuery] int daysAhead = 30)
    {
        var result = await _stockBalanceService.GetExpiringAsync(daysAhead);
        return Ok(result);
    }
}
