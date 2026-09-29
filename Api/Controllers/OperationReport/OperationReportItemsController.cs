using Api.Controllers;
using Application.DTOs;
using Application.DTOs.OperationReport;
using Application.Interfaces.OperationReport;
using Core.Entities;
using Core.Entities.OperationReport;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.OperationReport
{
    [Route("api/operation-report-items")]
    public class OperationReportItemsController : BaseController<OperationReportItemEntity, OperationReportItemDto, OperationReportItemDto, int>
    {
        private readonly IOperationReportItemService _operationReportItemService;

        public OperationReportItemsController(
            IOperationReportItemService service,
            ILogger<OperationReportItemsController> logger)
            : base(service, logger)
        {
            _operationReportItemService = service;
        }

        [HttpGet("by-report/{reportId}")]
        public async Task<ActionResult<IEnumerable<OperationReportItemDto>>> GetByReport(int reportId)
        {
            var result = await _operationReportItemService.GetByReportAsync(reportId);
            return Ok(result);
        }

        [HttpGet("by-unit/{unitNumber}")]
        public async Task<ActionResult<IEnumerable<OperationReportItemDto>>> GetByUnit(int unitNumber)
        {
            var result = await _operationReportItemService.GetByUnitAsync(unitNumber);
            return Ok(result);
        }
    }
}
