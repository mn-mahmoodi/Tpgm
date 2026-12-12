using Api.Configurations;
using Application.DTOs.Catalog;
using Application.Interfaces.Catalog;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Catalog;

[ApiController]
[Route("api/catalogs")]
[Authorize]
[ApiResultFilter]
public class CatalogController : ControllerBase
{
    private readonly ICatalogQueryService _queryService;
    private readonly ICatalogCommandService _commandService;
    private readonly ICatalogOrchestratorService _orchestrator;
    private readonly ILogger<CatalogController> _logger;

    public CatalogController(
        ICatalogQueryService queryService,
        ICatalogCommandService commandService,
        ICatalogOrchestratorService orchestrator,
        ILogger<CatalogController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _orchestrator = orchestrator;
        _logger = logger;
    }

    // ===== Query Operations =====

    [HttpGet]
    public async Task<ActionResult<ApiListResult<CatalogListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<CatalogListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<CatalogDto>> GetByCode(string code)
    {
        var result = await _queryService.GetByCodeAsync(code);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<ActionResult<IEnumerable<CatalogListDto>>> GetByCategory(int categoryId)
    {
        var result = await _queryService.GetByCategoryAsync(categoryId);
        return Ok(result);
    }

    [HttpGet("by-entry-type/{type}")]
    public async Task<ActionResult<IEnumerable<CatalogListDto>>> GetByEntryType(CatalogType type)
    {
        var result = await _queryService.GetByEntryTypeAsync(type);
        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<CatalogListDto>>> GetActive()
    {
        var result = await _queryService.GetActiveItemsAsync();
        return Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<CatalogListDto>>> GetLowStock()
    {
        var result = await _queryService.GetLowStockItemsAsync();
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiListResult<CatalogListDto>>> Search(
        [FromQuery] string? term,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _queryService.SearchAsync(
            term ?? search ?? string.Empty,
            page,
            pageSize);
        
        return Ok(new ApiListResult<CatalogListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("lookup")]
    public async Task<ActionResult<ApiListResult<CatalogLookupDto>>> Lookup(
        [FromQuery] CatalogLookupQuery query,
        CancellationToken ct)
    {
        var result = await _queryService.LookupAsync(query, ct);
        return Ok(new ApiListResult<CatalogLookupDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("lookup/{id:int}")]
    public async Task<ActionResult<CatalogLookupDto>> GetLookupById(int id, CancellationToken ct)
    {
        var result = await _queryService.GetLookupByIdAsync(id, ct);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost]
    public async Task<ActionResult<CatalogDto>> Create([FromBody] CatalogCreateDto dto)
    {
        var result = await _orchestrator.CreateWithSideEffectsAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CatalogUpdateDto dto)
    {
        await _orchestrator.UpdateWithSideEffectsAsync(
            id,
            dto,
            initialQuantity: dto.InitialQuantity,
            initialUnitCost: dto.InitialUnitCost,
            warehouseId: dto.PrimaryWarehouseId);
        
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.DeleteAsync(id);
        return NoContent();
    }

    // ===== State Management =====

    [HttpPatch("{id:int}/visibility")]
    public async Task<IActionResult> SetVisibility(
        int id,
        [FromBody] VisibilityLevel visibility)
    {
        await _commandService.SetVisibilityAsync(id, visibility);
        return NoContent();
    }

    [HttpPatch("{id:int}/active")]
    public async Task<IActionResult> ToggleActive(int id, [FromBody] bool isActive)
    {
        await _commandService.ToggleActiveAsync(id, isActive);
        return NoContent();
    }
}
