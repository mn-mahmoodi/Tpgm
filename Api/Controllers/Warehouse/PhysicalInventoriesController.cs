using Api.Configurations;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse;

[ApiController]
[Route("api/physical-inventories")]
[Authorize]
[ApiResultFilter]
public class PhysicalInventoriesController : ControllerBase
{
    private readonly IPhysicalInventoryQueryService _queryService;
    private readonly IPhysicalInventoryCommandService _commandService;
    private readonly ILogger<PhysicalInventoriesController> _logger;

    public PhysicalInventoriesController(
        IPhysicalInventoryQueryService queryService,
        IPhysicalInventoryCommandService commandService,
        ILogger<PhysicalInventoriesController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _logger = logger;
    }

    // ===== Query Operations =====

    [HttpGet]
    public async Task<ActionResult<ApiListResult<PhysicalInventoryListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<PhysicalInventoryListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PhysicalInventoryDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<ActionResult<IEnumerable<PhysicalInventoryListDto>>> GetByWarehouse(
        int warehouseId)
    {
        var result = await _queryService.GetByWarehouseAsync(warehouseId);
        return Ok(result);
    }

    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<IEnumerable<PhysicalInventoryListDto>>> GetByStatus(
        string status)
    {
        var result = await _queryService.GetByStatusAsync(status);
        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<PhysicalInventoryListDto>>> GetActive()
    {
        var result = await _queryService.GetActiveAsync();
        return Ok(result);
    }

    [HttpGet("by-date-range")]
    public async Task<ActionResult<IEnumerable<PhysicalInventoryListDto>>> GetByDateRange(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var result = await _queryService.GetByDateRangeAsync(startDate, endDate);
        return Ok(result);
    }

    [HttpGet("{id:int}/items")]
    public async Task<ActionResult<IEnumerable<PhysicalInventoryItemDto>>> GetItems(int id)
    {
        var result = await _queryService.GetItemsAsync(id);
        return Ok(result);
    }

    [HttpGet("{id:int}/discrepancies")]
    public async Task<ActionResult<IEnumerable<InventoryDiscrepancyDto>>> GetDiscrepancies(int id)
    {
        var result = await _queryService.GetDiscrepanciesAsync(id);
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost]
    public async Task<ActionResult<PhysicalInventoryDto>> Create(
        [FromBody] PhysicalInventoryCreateDto dto)
    {
        var result = await _commandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:int}/add-item")]
    public async Task<IActionResult> AddItem(
        int id,
        [FromBody] AddPhysicalInventoryItemDto itemDto)
    {
        await _commandService.AddItemAsync(id, itemDto);
        return NoContent();
    }

    [HttpPost("{id:int}/remove-item/{itemId:int}")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        await _commandService.RemoveItemAsync(id, itemId);
        return NoContent();
    }

    [HttpPatch("{id:int}/start")]
    public async Task<IActionResult> Start(int id)
    {
        await _commandService.StartAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, [FromBody] CompleteInventoryDto completeDto)
    {
        await _commandService.CompleteAsync(id, completeDto.Notes);
        return NoContent();
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelInventoryDto cancelDto)
    {
        await _commandService.CancelAsync(id, cancelDto.CancellationReason);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.DeleteAsync(id);
        return NoContent();
    }
}

// ===== DTOs =====

public class AddPhysicalInventoryItemDto
{
    public int CatalogItemId { get; set; }
    public decimal CountedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class CompleteInventoryDto
{
    public string? Notes { get; set; }
}

public class CancelInventoryDto
{
    public string? CancellationReason { get; set; }
}
