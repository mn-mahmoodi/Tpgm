using Api.Controllers;
using Application.DTOs;
using Application.Interfaces.OperationReport;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.OperationReport
{
    [Route("api/operation-reports")]
    public class OperationReportsController : BaseController<OperationReportEntity, OperationReportDto, int>
    {
        private readonly IOperationReportService _operationReportService;

        public OperationReportsController(
            IOperationReportService service,
            ILogger<OperationReportsController> logger)
            : base(service, logger)
        {
            _operationReportService = service;
        }

        [HttpGet("by-date-range")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetByDateRange(
            [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _operationReportService.GetByDateRangeAsync(from, to);
            return Ok(result);
        }

        [HttpGet("by-shift-engineer/{engineerId}")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetByShiftEngineer(int engineerId)
        {
            var result = await _operationReportService.GetByShiftEngineerAsync(engineerId);
            return Ok(result);
        }

        [HttpGet("pending-approval")]
        public async Task<ActionResult<IEnumerable<OperationReportDto>>> GetPendingApproval()
        {
            var result = await _operationReportService.GetPendingApprovalAsync();
            return Ok(result);
        }

        [HttpPost("approve/{id}")]
        public async Task<ActionResult<OperationReportDto>> Approve(int id, [FromBody] OperationReportApproveDto approveDto)
        {
            var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            var result = await _operationReportService.ApproveAsync(id, currentUserId, approveDto);
            return Ok(result);
        }

        // ===== Create =====
        [HttpPost("with-items")]
        public async Task<ActionResult<OperationReportDto>> CreateWithItems([FromBody] CreateOperationReportDto dto)
        {
            var result = await _operationReportService.CreateWithItemsAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // ===== Update =====
        [HttpPut("{id}/with-items")]
        public async Task<ActionResult<OperationReportDto>> UpdateWithItems(int id, [FromBody] UpdateOperationReportDto dto)
        {
            var result = await _operationReportService.UpdateWithItemsAsync(id, dto);
            return Ok(result);
        }
    }
}
