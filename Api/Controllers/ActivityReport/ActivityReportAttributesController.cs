using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.ActivityReport;
using Application.Services.ActivityReport;

namespace Api.Controllers.ActivityReport
{
    [ApiController]
    [Route("api/activity-report-attributes")]
    [Authorize]
    [ApiResultFilter]
    public class ActivityReportAttributesController : ControllerBase
    {
        private readonly IActivityReportAttributeService _service;

        public ActivityReportAttributesController(IActivityReportAttributeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAttributes(
            [FromQuery] int? requirementTypeId,
            [FromQuery] string? scopeIds,
            [FromQuery] int? unitNumber,
            [FromQuery] string? reportTypeIds)
        {
            var result = await _service.GetByFilterAsync(
                requirementTypeId, ParseIds(scopeIds), unitNumber, ParseIds(reportTypeIds));
            return Ok(result);
        }

        private static List<int>? ParseIds(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            var ids = value
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => int.TryParse(x, out _))
                .Select(int.Parse)
                .Distinct()
                .ToList();

            return ids.Count == 0 ? null : ids;
        }


        // درخواست واحد برای فرم گزارش: همه فیلدهای پویای یک نوع گزارش
        // (همه Scopeها در یک پاسخ — فرانت بر اساس scopeId گروه‌بندی و تب می‌سازد)
        [HttpGet("by-report-type/{reportTypeId}")]
        public async Task<IActionResult> GetByReportType(int reportTypeId)
        {
            var result = await _service.GetByReportTypeAsync(reportTypeId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateActivityReportAttributeDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateActivityReportAttributeDto dto)
        {
            return Ok(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }
    }
}
