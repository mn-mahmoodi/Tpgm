using Api.Configurations;
using Application.DTOs;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Application.Interfaces.Common;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport;

[ApiController]
[Route("api/activity-reports")]
[Authorize]
[ApiResultFilter]
public class ActivityReportsController : ControllerBase
{
    private readonly IActivityReportQueryService _queryService;
    private readonly IActivityReportCommandService _commandService;
    private readonly ICurrentUserService _currentUserService;

    public ActivityReportsController(
        IActivityReportQueryService queryService,
        IActivityReportCommandService commandService,
        ICurrentUserService currentUserService)
    {
        _queryService = queryService;
        _commandService = commandService;
        _currentUserService = currentUserService;
    }

    // ===== Query Operations =====

    [HttpGet]
    public virtual async Task<ActionResult<ApiListResult<ActivityReportListDto>>> GetAll(
        [FromQuery] QueryParameters? parameters = null,
        [FromQuery] int? reportTypeId = null)
    {
        parameters ??= new QueryParameters { Page = 1, PageSize = 20 };

        // اعمال فیلتر نوع گزارش
        if (reportTypeId.HasValue)
        {
            var typeFilter = $"ReportTypeId eq {reportTypeId.Value}";
            parameters.Filter = string.IsNullOrEmpty(parameters.Filter)
                ? typeFilter
                : $"{parameters.Filter} and {typeFilter}";
        }

        var result = await _queryService.QueryAsync(parameters);
        var listResult = new ApiListResult<ActivityReportListDto>(
            result.Items,
            result.Page,
            result.PageSize,
            result.TotalCount
        );

        return Ok(listResult);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ActivityReportDto>> GetById(int id)
    {
        var result = await _queryService.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    [HttpGet("by-date-range")]
    public async Task<ActionResult<IEnumerable<ActivityReportDto>>> GetByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        var result = await _queryService.GetByDateRangeAsync(from, to);
        return Ok(result);
    }

    [HttpGet("by-shift-engineer/{engineerId}")]
    public async Task<ActionResult<IEnumerable<ActivityReportDto>>> GetByShiftEngineer(int engineerId)
    {
        var result = await _queryService.GetByShiftEngineerAsync(engineerId);
        return Ok(result);
    }

    [HttpGet("pending-approval")]
    public async Task<ActionResult<IEnumerable<ActivityReportDto>>> GetPendingApproval()
    {
        var result = await _queryService.GetPendingApprovalAsync();
        return Ok(result);
    }

    [HttpGet("previous-remarks/{currentId}")]
    public async Task<ActionResult<string>> GetPreviousNextReportRemarks(int currentId)
    {
        var result = await _queryService.GetPreviousNextReportRemarksAsync(currentId);
        return Ok(result);
    }

    [HttpGet("exists")]
    public async Task<IActionResult> Exists([FromQuery] int orgUnitId, [FromQuery] DateTime reportDate)
    {
        var exists = await _queryService.ExistsAsync(orgUnitId, reportDate);
        return Ok(new { isSuccess = true, data = exists });
    }

    [HttpGet("current-asset-statuses")]
    public async Task<ActionResult<Dictionary<int, AssetCurrentStatusDto>>> GetCurrentAssetStatuses(
        [FromQuery] string? assetIds)
    {
        if (string.IsNullOrWhiteSpace(assetIds))
            return Ok(new Dictionary<int, AssetCurrentStatusDto>());

        var ids = assetIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
        var result = await _queryService.GetCurrentAssetStatusesAsync(ids);
        return Ok(result);
    }

    [HttpGet("last-activity-results")]
    public async Task<ActionResult<Dictionary<int, LastActivityResultDto>>> GetLastActivityResults(
        [FromQuery] string? attributeIds)
    {
        if (string.IsNullOrWhiteSpace(attributeIds))
            return Ok(new Dictionary<int, LastActivityResultDto>());

        var ids = attributeIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
        var result = await _queryService.GetLastActivityResultsAsync(ids);
        return Ok(result);
    }

    [HttpGet("asset-status-history-summary")]
    public async Task<ActionResult<Dictionary<int, AssetLastStatusChangeDto>>> GetAssetStatusHistorySummary(
        [FromQuery] string? assetIds)
    {
        if (string.IsNullOrWhiteSpace(assetIds))
            return Ok(new Dictionary<int, AssetLastStatusChangeDto>());

        var ids = assetIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();
        var result = await _queryService.GetAssetLastStatusChangesAsync(ids);
        return Ok(result);
    }

    [HttpGet("asset-status-history/{assetId}")]
    public async Task<ActionResult<List<AssetLastStatusChangeDto>>> GetAssetStatusHistory(
        int assetId,
        [FromQuery] int take = 20)
    {
        take = Math.Clamp(take, 1, 200);
        var result = await _queryService.GetAssetStatusHistoryAsync(assetId, take);
        return Ok(result);
    }

    [HttpGet("activity-history/{attributeId}")]
    public async Task<ActionResult<List<ActivityHistoryDto>>> GetActivityHistory(
        int attributeId,
        [FromQuery] int take = 20)
    {
        take = Math.Clamp(take, 1, 200);
        var result = await _queryService.GetActivityHistoryAsync(attributeId, take);
        return Ok(result);
    }

    // ===== Command Operations =====

    [HttpPost("with-items")]
    public async Task<ActionResult<ActivityReportDto>> CreateWithItems(
        [FromBody] ActivityReportCreateDto dto)
    {
        var result = await _commandService.CreateWithItemsAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}/with-items")]
    public async Task<ActionResult<ActivityReportDto>> UpdateWithItems(
        int id,
        [FromBody] ActivityReportCreateDto dto)
    {
        var result = await _commandService.UpdateWithItemsAsync(id, dto);
        return Ok(result);
    }

    [HttpPost("approve/{id}")]
    public async Task<ActionResult<ActivityReportDto>> Approve(
        int id,
        [FromBody] ActivityReportApproveDto approveDto)
    {
        var currentUserId = _currentUserService.UserId ?? 0;
        var result = await _commandService.ApproveAsync(id, currentUserId, approveDto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _commandService.DeleteAsync(id);
        return NoContent();
    }

    [HttpDelete("{id}/soft")]
    public async Task<IActionResult> SoftDelete(int id)
    {
        await _commandService.SoftDeleteAsync(id);
        return NoContent();
    }
}
