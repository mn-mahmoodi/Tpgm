using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/storage-locations")]
[Authorize]
[ApiResultFilter]
public class StorageLocationsController : BaseController<StorageLocationEntity, StorageLocationDto, StorageLocationDto, int>
{
    private readonly IStorageLocationService _storageLocationService;

    public StorageLocationsController(
        IStorageLocationService storageLocationService,
        ILogger<StorageLocationsController> logger)
        : base(storageLocationService, logger)
    {
        _storageLocationService = storageLocationService;
    }

    /// <summary>
    /// دریافت محل‌های ذخیره‌سازی یک انبار
    /// </summary>
    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetByWarehouse(
        int warehouseId)
    {
        var result = await _storageLocationService.GetByWarehouseAsync(warehouseId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت محل‌های ذخیره‌سازی فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetActive()
    {
        var result = await _storageLocationService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت ظرفیت محل ذخیره‌سازی
    /// </summary>
    [HttpGet("{id:int}/capacity")]
    public async Task<ActionResult<StorageCapacityDto>> GetCapacity(int id)
    {
        var result = await _storageLocationService.GetCapacityAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// دریافت محل‌های ذخیره‌سازی پر
    /// </summary>
    [HttpGet("full")]
    public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetFull()
    {
        var result = await _storageLocationService.GetFullLocationsAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت محل‌های ذخیره‌سازی خالی
    /// </summary>
    [HttpGet("empty")]
    public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetEmpty()
    {
        var result = await _storageLocationService.GetEmptyLocationsAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت محل‌های ذخیره‌سازی بر اساس نوع
    /// </summary>
    [HttpGet("by-type/{type}")]
    public async Task<ActionResult<IEnumerable<StorageLocationDto>>> GetByType(string type)
    {
        var result = await _storageLocationService.GetByTypeAsync(type);
        return Ok(result);
    }

    /// <summary>
    /// بررسی دسترسی‌پذیری محل ذخیره‌سازی
    /// </summary>
    [HttpGet("{id:int}/accessibility")]
    public async Task<ActionResult<bool>> CheckAccessibility(int id)
    {
        var result = await _storageLocationService.CheckAccessibilityAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// بروزرسانی وضعیت محل ذخیره‌سازی
    /// </summary>
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateLocationStatusDto statusDto)
    {
        await _storageLocationService.UpdateStatusAsync(id, statusDto.Status);
        return NoContent();
    }
}

/// <summary>
/// DTO برای اطلاعات ظرفیت
/// </summary>
public class StorageCapacityDto
{
    public int StorageLocationId { get; set; }
    public decimal TotalCapacity { get; set; }
    public decimal UsedCapacity { get; set; }
    public decimal AvailableCapacity { get; set; }
    public decimal UtilizationPercentage { get; set; }
}

/// <summary>
/// DTO برای بروزرسانی وضعیت
/// </summary>
public class UpdateLocationStatusDto
{
    public string? Status { get; set; }
}
