using Api.Controllers;
using Application.DTOs;
using Application.Interfaces.OperationReport;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.OperationReport
{
    [Route("api/operation-visits")]
    public class OperationVisitsController : BaseController<OperationVisitEntity, OperationVisitDto, OperationVisitDto, int>
    {
        private readonly IOperationVisitService _operationVisitService;

        public OperationVisitsController(
            IOperationVisitService service,
            ILogger<OperationVisitsController> logger)
            : base(service, logger)
        {
            _operationVisitService = service;
        }

        [HttpGet("by-report-item/{itemId}")]
        public async Task<ActionResult<IEnumerable<OperationVisitDto>>> GetByReportItem(int itemId)
        {
            var result = await _operationVisitService.GetByReportItemAsync(itemId);
            return Ok(result);
        }
    }
}
