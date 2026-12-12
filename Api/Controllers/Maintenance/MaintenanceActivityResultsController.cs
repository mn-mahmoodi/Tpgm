using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/maintenance-activity-results")]
[Authorize]
[ApiResultFilter]
public class MaintenanceActivityResultsController : BaseController<MaintenanceActivityResultEntity, MaintenanceActivityResultDto, MaintenanceActivityResultDto, int>
{
    private readonly IMaintenanceActivityResultService _resultService;

    public MaintenanceActivityResultsController(
        IMaintenanceActivityResultService resultService,
        ILogger<MaintenanceActivityResultsController> logger)
        : base(resultService, logger)
    {
        _resultService = resultService;
    }

    /// <summary>
    /// دریافت نتایج یک فعالیت نگهداری
    /// </summary>
    [HttpGet("by-activity/{activityId:int}")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityResultDto>>> GetByActivity(
        int activityId)
    {
        var result = await _resultService.GetByActivityAsync(activityId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت نتایج یک کار نگهداری
    /// </summary>
    [HttpGet("by-work-order/{workOrderId:int}")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityResultDto>>> GetByWorkOrder(
        int workOrderId)
    {
        var result = await _resultService.GetByWorkOrderAsync(workOrderId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت نتایج بر اساس وضعیت
    /// </summary>
    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<IEnumerable<MaintenanceActivityResultDto>>> GetByStatus(
        string status)
    {
        var result = await _resultService.GetByStatusAsync(status);
        return Ok(result);
    }

    /// <summary>
    /// ثبت نتیجه برای یک فعالیت
    /// </summary>
    [HttpPost("{id:int}/record")]
    public async Task<ActionResult<MaintenanceActivityResultDto>> RecordResult(
        int id,
        [FromBody] RecordActivityResultDto recordDto)
    {
        var result = await _resultService.RecordResultAsync(id, recordDto);
        return Ok(result);
    }
}

/// <summary>
/// DTO برای ثبت نتیجه فعالیت نگهداری
/// </summary>
public class RecordActivityResultDto
{
    public string? Result { get; set; }
    public string? Notes { get; set; }
    public DateTime RecordedAt { get; set; }
}
