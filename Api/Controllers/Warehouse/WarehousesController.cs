using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/warehouses")]
[Authorize]
[ApiResultFilter]
public class WarehousesController : BaseController<WarehouseEntity, WarehouseDto, WarehouseDto, int>
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(
        IWarehouseService warehouseService,
        ILogger<WarehousesController> logger)
        : base(warehouseService, logger)
    {
        _warehouseService = warehouseService;
    }

    /// <summary>
    /// دریافت انبارهای فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetActive()
    {
        var result = await _warehouseService.GetActiveWarehousesAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت انبارها براساس نوع
    /// </summary>
    [HttpGet("by-type/{warehouseType}")]
    public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetByType(short warehouseType)
    {
        var result = await _warehouseService.GetByTypeAsync(warehouseType);
        return Ok(result);
    }
}
