using Api.Configurations;
using Application.DTOs.ActivityReport;
using Application.Interfaces;
using Application.Services.ActivityReport;
using Core.Entities.ActivityReport;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport
{
    // ⭐ ارث‌بری از BaseController
    [ApiController]
    [Route("api/activity-report-attributes")]
    [Authorize]
    [ApiResultFilter]
    public class ActivityReportAttributesController : BaseController<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>
    {
        private readonly IActivityReportAttributeService _attributeService;

        public ActivityReportAttributesController(
            IActivityReportAttributeService attributeService,
            ILogger<ActivityReportAttributesController> logger)
            : base(attributeService, logger)
        {
            _attributeService = attributeService;
        }

        // متد اختصاصی برای واکشی فیلدهای یک نوع گزارش
        [HttpGet("by-report-type/{reportTypeId}")]
        public async Task<IActionResult> GetByReportType(int reportTypeId)
        {
            var result = await _attributeService.GetByReportTypeAsync(reportTypeId);
            return Ok(result);
        }

        // متد GetAttributes (اختصاصی) از قبل وجود داشت
        [HttpGet("filter")]
        public async Task<IActionResult> GetAttributes([FromQuery] int? requirementTypeId, [FromQuery] string? scopeIds, [FromQuery] int? unitNumber, [FromQuery] string? reportTypeIds)
        {
            var result = await _attributeService.GetByFilterAsync(
                requirementTypeId, ParseIds(scopeIds), unitNumber, ParseIds(reportTypeIds));
            return Ok(result);
        }

        private static List<int>? ParseIds(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var ids = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                           .Select(x => x.Trim())
                           .Where(x => int.TryParse(x, out _))
                           .Select(int.Parse)
                           .Distinct()
                           .ToList();
            return ids.Count == 0 ? null : ids;
        }

        // متدهای Create/Update/Delete از BaseController به ارث می‌رسند
    }
}