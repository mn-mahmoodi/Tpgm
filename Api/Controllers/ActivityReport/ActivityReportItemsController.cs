using Api.Controllers;
using Application.DTOs;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Core.Entities;
using Core.Entities.ActivityReport;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport
{
    [Route("api/activity-report-items")]
    public class ActivityReportItemsController : BaseController<ActivityReportItemEntity, ActivityReportItemDto, ActivityReportItemDto, int>
    {
        private readonly IActivityReportItemService _operationReportItemService;

        public ActivityReportItemsController(
            IActivityReportItemService service,
            ILogger<ActivityReportItemsController> logger)
            : base(service, logger)
        {
            _operationReportItemService = service;
        }

        [HttpGet("by-report/{reportId}")]
        public async Task<ActionResult<IEnumerable<ActivityReportItemDto>>> GetByReport(int reportId)
        {
            var result = await _operationReportItemService.GetByReportAsync(reportId);
            return Ok(result);
        }

        [HttpGet("by-unit/{unitNumber}")]
        public async Task<ActionResult<IEnumerable<ActivityReportItemDto>>> GetByUnit(int unitNumber)
        {
            var result = await _operationReportItemService.GetByUnitAsync(unitNumber);
            return Ok(result);
        }
    }
}
