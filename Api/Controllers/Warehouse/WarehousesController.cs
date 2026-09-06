using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehousesController : BaseController<WarehouseEntity, WarehouseDto, WarehouseDto, int>
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(
        IWarehouseService warehouseService,
        ILogger<BaseController<WarehouseEntity, WarehouseDto, WarehouseDto, int>> logger)
        : base(warehouseService, logger)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetActiveWarehouses()
    {
        var warehouses = await _warehouseService.GetActiveWarehousesAsync();
        return Ok(warehouses);
    }

    [HttpGet("by-type/{warehouseType}")]
    public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetByType(WarehouseType warehouseType)
    {
        var warehouses = await _warehouseService.GetByTypeAsync(warehouseType);
        return Ok(warehouses);
    }
}

