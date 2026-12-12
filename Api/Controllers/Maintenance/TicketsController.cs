using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using Application.Interfaces.Maintenance;
using Application.Interfaces.WorkOrder;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/tickets")]
[Authorize]
[ApiResultFilter]
public class TicketsController : ControllerBase
{
    private readonly ITicketQueryService _queryService;
    private readonly ITicketCommandService _commandService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(
        ITicketQueryService queryService,
        ITicketCommandService commandService,
        ILogger<TicketsController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _logger = logger;
    }

    // ===== Query Operations =====

    [HttpGet]
    public async Task<ActionResult<ApiListResult<TicketListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<TicketListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<ApiListResult<TicketListDto>>> GetByAsset(
        int assetId,
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.GetByAssetAsync(assetId, parameters);
        
        return Ok(new ApiListResult<TicketListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<IEnumerable<TicketListDto>>> GetByStatus(
        TicketStatus status)
    {
        var result = await _queryService.GetByStatusAsync(status);
        return Ok(result);
    }

    [HttpGet("open")]
    public async Task<ActionResult<IEnumerable<TicketListDto>>> GetOpen()
    {
        var result = await _queryService.GetOpenTicketsAsync();
        return Ok(result);
    }

    [HttpGet("high-priority")]
    public async Task<ActionResult<IEnumerable<TicketListDto>>> GetHighPriority()
    {
        var result = await _queryService.GetHighPriorityAsync();
        return Ok(result);
    }

    [HttpGet("by-priority/{priority}")]
    public async Task<ActionResult<IEnumerable<TicketListDto>>> GetByPriority(
        TicketPriority priority)
    {
        var result = await _queryService.GetByPriorityAsync(priority);
        return Ok(result);
    }

    [HttpGet("my-assigned")]
    public async Task<ActionResult<IEnumerable<TicketListDto>>> GetMyAssigned()
    {
        var result = await _queryService.GetMyAssignedTicketsAsync();
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create([FromBody] TicketCreateDto dto)
    {
        var result = await _commandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TicketUpdateDto dto)
    {
        await _commandService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateStatusDto statusDto)
    {
        await _commandService.UpdateStatusAsync(id, statusDto.Status);
        return NoContent();
    }

    [HttpPatch("{id:int}/priority")]
    public async Task<IActionResult> UpdatePriority(
        int id,
        [FromBody] UpdatePriorityDto priorityDto)
    {
        await _commandService.UpdatePriorityAsync(id, priorityDto.Priority);
        return NoContent();
    }

    [HttpPatch("{id:int}/assign")]
    public async Task<IActionResult> Assign(
        int id,
        [FromBody] AssignTicketDto assignDto)
    {
        await _commandService.AssignAsync(id, assignDto.AssignedToUserId);
        return NoContent();
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(
        int id,
        [FromBody] CloseTicketDto closeDto)
    {
        await _commandService.CloseAsync(id, closeDto.ClosureReason);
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

public class UpdateStatusDto
{
    public TicketStatus Status { get; set; }
}

public class UpdatePriorityDto
{
    public TicketPriority Priority { get; set; }
}

public class AssignTicketDto
{
    public int AssignedToUserId { get; set; }
}

public class CloseTicketDto
{
    public string? ClosureReason { get; set; }
}
