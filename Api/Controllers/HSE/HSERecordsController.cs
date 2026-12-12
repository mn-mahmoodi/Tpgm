using Api.Configurations;
using Application.DTOs.HSE;
using Application.Interfaces.HSE;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.HSE;

[ApiController]
[Route("api/hse-records")]
[Authorize]
[ApiResultFilter]
public class HSERecordsController : ControllerBase
{
    private readonly IHSERecordQueryService _queryService;
    private readonly IHSERecordCommandService _commandService;
    private readonly ILogger<HSERecordsController> _logger;

    public HSERecordsController(
        IHSERecordQueryService queryService,
        IHSERecordCommandService commandService,
        ILogger<HSERecordsController> logger)
    {
        _queryService = queryService;
        _commandService = commandService;
        _logger = logger;
    }

    // ===== Query Operations =====

    [HttpGet]
    public async Task<ActionResult<ApiListResult<HSERecordListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };
        var result = await _queryService.QueryAsync(parameters);
        
        return Ok(new ApiListResult<HSERecordListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HSERecordDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<IEnumerable<HSERecordListDto>>> GetByAsset(int assetId)
    {
        var result = await _queryService.GetByAssetAsync(assetId);
        return Ok(result);
    }

    [HttpGet("by-date-range")]
    public async Task<ActionResult<IEnumerable<HSERecordListDto>>> GetByDateRange(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var result = await _queryService.GetByDateRangeAsync(startDate, endDate);
        return Ok(result);
    }

    [HttpGet("high-risk")]
    public async Task<ActionResult<IEnumerable<HSERecordListDto>>> GetHighRisk()
    {
        var result = await _queryService.GetHighRiskRecordsAsync();
        return Ok(result);
    }

    [HttpGet("unresolved")]
    public async Task<ActionResult<IEnumerable<HSERecordListDto>>> GetUnresolved()
    {
        var result = await _queryService.GetUnresolvedAsync();
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost]
    public async Task<ActionResult<HSERecordDto>> Create([FromBody] HSERecordCreateDto dto)
    {
        var result = await _commandService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] HSERecordUpdateDto dto)
    {
        await _commandService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpPatch("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(
        int id,
        [FromBody] ResolveHSERecordDto resolveDto)
    {
        await _commandService.ResolveAsync(id, resolveDto.ResolutionNotes);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.DeleteAsync(id);
        return NoContent();
    }
}

public class ResolveHSERecordDto
{
    public string? ResolutionNotes { get; set; }
}
