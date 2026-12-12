using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/inventory-locations")]
[Authorize]
[ApiResultFilter]
public class InventoryLocationsController : BaseController<InventoryLocationEntity, InventoryLocationDto, InventoryLocationDto, int>
{
    private readonly IInventoryLocationService _inventoryLocationService;

    public InventoryLocationsController(
        IInventoryLocationService inventoryLocationService,
        ILogger<InventoryLocationsController> logger)
        : base(inventoryLocationService, logger)
    {
        _inventoryLocationService = inventoryLocationService;
    }

    /// <summary>
    /// دریافت موقعیت‌های موجودی یک کاتالوگ
    /// </summary>
    [HttpGet("by-catalog/{catalogId:int}")]
    public async Task<ActionResult<IEnumerable<InventoryLocationDto>>> GetByCatalog(int catalogId)
    {
        var result = await _inventoryLocationService.GetByCatalogAsync(catalogId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موقعیت‌های موجودی یک انبار
    /// </summary>
    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<ActionResult<IEnumerable<InventoryLocationDto>>> GetByWarehouse(
        int warehouseId)
    {
        var result = await _inventoryLocationService.GetByWarehouseAsync(warehouseId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موقعیت‌های موجودی یک محل ذخیره‌سازی
    /// </summary>
    [HttpGet("by-storage-location/{storageLocationId:int}")]
    public async Task<ActionResult<IEnumerable<InventoryLocationDto>>> GetByStorageLocation(
        int storageLocationId)
    {
        var result = await _inventoryLocationService.GetByStorageLocationAsync(storageLocationId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت موقعیت‌های موجودی کم‌ذخیره
    /// </summary>
    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<InventoryLocationDto>>> GetLowStock()
    {
        var result = await _inventoryLocationService.GetLowStockLocationsAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت موقعیت‌های موجودی تمام‌شده
    /// </summary>
    [HttpGet("out-of-stock")]
    public async Task<ActionResult<IEnumerable<InventoryLocationDto>>> GetOutOfStock()
    {
        var result = await _inventoryLocationService.GetOutOfStockLocationsAsync();
        return Ok(result);
    }

    /// <summary>
    /// تازه‌سازی سطح موجودی
    /// </summary>
    [HttpPatch("{id:int}/refresh")]
    public async Task<IActionResult> RefreshQuantity(int id)
    {
        await _inventoryLocationService.RefreshQuantityAsync(id);
        return NoContent();
    }

    /// <summary>
    /// انتقال موجودی بین موقعیت‌ها
    /// </summary>
    [HttpPost("{id:int}/transfer")]
    public async Task<IActionResult> Transfer(
        int id,
        [FromBody] TransferInventoryDto transferDto)
    {
        await _inventoryLocationService.TransferAsync(
            id,
            transferDto.TargetLocationId,
            transferDto.Quantity);
        return NoContent();
    }
}

public class TransferInventoryDto
{
    public int TargetLocationId { get; set; }
    public decimal Quantity { get; set; }
}
