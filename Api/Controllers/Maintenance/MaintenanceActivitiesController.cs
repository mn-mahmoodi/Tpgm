using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/maintenance-activities")]
[Authorize]
[ApiResultFilter]
public class MaintenanceActivitiesController : ControllerBase
{
    private readonly IMaintenanceActivityQueryService _queryService;
    private readonly IMaintenanceActivityCommandService _commandService;
    private readonly ILogger<MaintenanceActivitiesController> _logger;

    public MaintenanceActivitiesController(
        IMaintenanceActivityQueryService queryService,
        IMaintenanceActivityCommandService commandService,
        ILogger<MaintenanceActivitiesController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _logger = logger;
    }

    // ===== Query Operations =====

    [HttpGet]
    public async Task<ActionResult<ApiListResult<MaintenanceActivityListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<MaintenanceActivityListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaintenanceActivityDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<ApiListResult<MaintenanceActivityListDto>>> GetByAsset(
        int assetId,
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.GetByAssetAsync(assetId, parameters);
        
        return Ok(new ApiListResult<MaintenanceActivityListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("by-type/{type}")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityListDto>>> GetByType(
        string type)
    {
        var result = await _queryService.GetByTypeAsync(type);
        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityListDto>>> GetActive()
    {
        var result = await _queryService.GetActiveAsync();
        return Ok(result);
    }

    [HttpGet("by-checklist/{checklistId:int}")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityListDto>>> GetByChecklist(
        int checklistId)
    {
        var result = await _queryService.GetByChecklistAsync(checklistId);
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost]
    public async Task<ActionResult<MaintenanceActivityDto>> Create(
        [FromBody] MaintenanceActivityCreateDto dto)
    {
        var result = await _commandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] MaintenanceActivityUpdateDto dto)
    {
        await _commandService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/toggle-active")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        await _commandService.ToggleActiveAsync(id);
        return NoContent();
    }
}
