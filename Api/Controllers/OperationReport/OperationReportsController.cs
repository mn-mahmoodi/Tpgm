using Api.Configurations;
using Application.DTOs;
using Application.DTOs.OperationReport;
using Application.Interfaces.OperationReport;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.OperationReport
{
    [ApiController]
    [Route("api/operation-reports")]
    [Authorize]
    [ApiResultFilter]
    public class OperationReportsController : ControllerBase
    {
        private readonly IOperationReportQueryService _queryService;
        private readonly IOperationReportCommandService _commandService;

        public OperationReportsController(
            IOperationReportQueryService queryService,
            IOperationReportCommandService commandService)
        {
            _queryService = queryService;
            _commandService = commandService;
        }

        // ===== Read =====

        [HttpGet]
        public virtual async Task<ActionResult<ApiListResult<OperationReportListDto>>> GetAll(
            [FromQuery] QueryParameters? parameters = null,
            [FromQuery] int? reportTypeId = null)
        {
            try
            {
                parameters ??= new QueryParameters();

                // گام X: اعمال فیلتر نوع گزارش (ترکیب با فیلتر موجود)
                if (reportTypeId.HasValue)
                {
                    var typeFilter = $"ReportTypeId eq {reportTypeId.Value}";
                    parameters.Filter = string.IsNullOrEmpty(parameters.Filter)
                        ? typeFilter
                        : $"{parameters.Filter} and {typeFilter}";
                }

                PagedResult<OperationReportListDto> result;
                bool usePagination = parameters.PageSize != 20 ||
                    parameters.Page != 1 ||
                    !string.IsNullOrEmpty(parameters.Search) ||
                    !string.IsNullOrEmpty(parameters.Filter) ||
                    !string.IsNullOrEmpty(parameters.Sort) ||
                    !string.IsNullOrEmpty(parameters.Include) ||
                    reportTypeId.HasValue;

                if (usePagination)
                {
                    if (parameters!.Page <= 0) parameters.Page = 1;
                    if (parameters.PageSize <= 0) parameters.PageSize = 20;
                    result = await _queryService.QueryAsync(parameters);
                }
                else
                {
                    var allItems = await _queryService.GetAllAsync();
                    var itemsList = allItems.ToList();
                    result = new PagedResult<OperationReportListDto>
                    {
                        Items = itemsList,
                        Page = 1,
                        PageSize = itemsList.Count > 0 ? itemsList.Count : 1,
                        TotalCount = itemsList.Count
                    };
                }

                var listResult = new ApiListResult<OperationReportListDto>(
                    result.Items,
                    result.Page,
                    result.PageSize,
                    result.TotalCount
                );

                return Ok(listResult);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiListResult<OperationReportListDto>.Error(
                    ApiResultStatusCode.ServerError,
                    "خطا در دریافت اطلاعات"
                ));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OperationReportDto>> GetById(int id)
        {
            var result = await _queryService.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-date-range")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetByDateRange(
            [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _queryService.GetByDateRangeAsync(from, to);
            return Ok(result);
        }

        [HttpGet("by-shift-engineer/{engineerId}")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetByShiftEngineer(int engineerId)
        {
            var result = await _queryService.GetByShiftEngineerAsync(engineerId);
            return Ok(result);
        }

        [HttpGet("pending-approval")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetPendingApproval()
        {
            var result = await _queryService.GetPendingApprovalAsync();
            return Ok(result);
        }

        [HttpGet("previous-remarks/{currentId}")]
        public async Task<ActionResult<string>> GetPreviousNextShiftRemarks(int currentId)
        {
            var result = await _queryService.GetPreviousNextShiftRemarksAsync(currentId);
            return Ok(result);
        }

        [HttpGet("exists")]
        public async Task<IActionResult> Exists([FromQuery] int shiftTypeId, [FromQuery] DateTime reportDate)
        {
            var exists = await _queryService.ExistsAsync(shiftTypeId, reportDate);
            return Ok(new { isSuccess = true, data = exists });
        }

        [HttpGet("current-asset-statuses")]
        public async Task<ActionResult<Dictionary<int, AssetCurrentStatusDto>>> GetCurrentAssetStatuses([FromQuery] string? assetIds)
        {
            if (string.IsNullOrWhiteSpace(assetIds)) return Ok(new Dictionary<int, AssetCurrentStatusDto>());
            var ids = assetIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            var result = await _queryService.GetCurrentAssetStatusesAsync(ids);
            return Ok(result);
        }

        [HttpGet("last-activity-results")]
        public async Task<ActionResult<Dictionary<int, LastActivityResultDto>>> GetLastActivityResults([FromQuery] string? attributeIds)
        {
            if (string.IsNullOrWhiteSpace(attributeIds)) return Ok(new Dictionary<int, LastActivityResultDto>());
            var ids = attributeIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            var result = await _queryService.GetLastActivityResultsAsync(ids);
            return Ok(result);
        }

        [HttpGet("asset-status-history-summary")]
        public async Task<ActionResult<Dictionary<int, AssetLastStatusChangeDto>>> GetAssetStatusHistorySummary([FromQuery] string? assetIds)
        {
            if (string.IsNullOrWhiteSpace(assetIds)) return Ok(new Dictionary<int, AssetLastStatusChangeDto>());
            var ids = assetIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            var result = await _queryService.GetAssetLastStatusChangesAsync(ids);
            return Ok(result);
        }

        [HttpGet("asset-status-history/{assetId}")]
        public async Task<ActionResult<List<AssetLastStatusChangeDto>>> GetAssetStatusHistory(int assetId, [FromQuery] int take = 20)
        {
            if (take <= 0) take = 20;
            if (take > 200) take = 200;
            var result = await _queryService.GetAssetStatusHistoryAsync(assetId, take);
            return Ok(result);
        }

        [HttpGet("activity-history/{attributeId}")]
        public async Task<ActionResult<List<ActivityHistoryDto>>> GetActivityHistory(int attributeId, [FromQuery] int take = 20)
        {
            if (take <= 0) take = 20;
            if (take > 200) take = 200;
            var result = await _queryService.GetActivityHistoryAsync(attributeId, take);
            return Ok(result);
        }

        // ===== Write =====

        [HttpPost("with-items")]
        public async Task<ActionResult<OperationReportDto>> CreateWithItems([FromBody] CreateOperationReportDto dto)
        {
            var result = await _commandService.CreateWithItemsAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}/with-items")]
        public async Task<ActionResult<OperationReportDto>> UpdateWithItems(int id, [FromBody] UpdateOperationReportDto dto)
        {
            var result = await _commandService.UpdateWithItemsAsync(id, dto);
            return Ok(result);
        }

        [HttpPost("approve/{id}")]
        public async Task<ActionResult<OperationReportDto>> Approve(int id, [FromBody] OperationReportApproveDto approveDto)
        {
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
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
}
