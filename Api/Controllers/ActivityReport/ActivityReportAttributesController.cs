using Api.Configurations;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport
{
    [ApiController]
    [Route("api/activity-report-attributes")]
    [Authorize]
    [ApiResultFilter]
    public class ActivityReportAttributesController : ControllerBase
    {
        private readonly IActivityReportAttributeQueryService _queryService;
        private readonly IActivityReportAttributeCommandService _commandService;

        public ActivityReportAttributesController(
            IActivityReportAttributeQueryService queryService,
            IActivityReportAttributeCommandService commandService)
        {
            _queryService = queryService;
            _commandService = commandService;
        }

        // ⭐ ۱. اضافه کردن متد GetAll برای رفع خطای 404 (آدرس پایه)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters? parameters = null)
        {
            // اگر فرانت پارامتر می‌فرستد (صفحه‌بندی، فیلتر و...)
            if (parameters != null && (!string.IsNullOrEmpty(parameters.Filter) || parameters.Page > 1))
            {
                var result = await _queryService.QueryAsync(parameters);
                return Ok(new ApiListResult<ActivityReportAttributeDto>(result.Items, result.Page, result.PageSize, result.TotalCount));
            }

            // اگر بدون پارامتر است، همه را برمی‌گرداند
            var allItems = await _queryService.GetAllAsync();
            var itemsList = allItems.ToList();
            return Ok(new ApiListResult<ActivityReportAttributeDto>(itemsList, 1, itemsList.Count, itemsList.Count));
        }

        // ⭐ ۲. متدهایی که از قبل داشتیم
        [HttpGet("by-report-type/{reportTypeId}")]
        public async Task<IActionResult> GetByReportType(int reportTypeId)
        {
            return Ok(await _queryService.GetByReportTypeAsync(reportTypeId));
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetByFilter([FromQuery] int? requirementTypeId, [FromQuery] string? scopeIds, [FromQuery] int? unitNumber, [FromQuery] string? reportTypeIds)
        {
            return Ok(await _queryService.GetByFilterAsync(requirementTypeId, ParseIds(scopeIds), unitNumber, ParseIds(reportTypeIds)));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _queryService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // ⭐ ۳. اضافه کردن متد برای آدرس /values (اگر فرانت به آن نیاز دارد)
        [HttpGet("values")]
        public async Task<IActionResult> GetValues([FromQuery] string? type)
        {
            // این متد معمولاً برای گرفتن مقادیر Enum یا لیست‌های ساده استفاده می‌شود.
            // اگر کاربرد خاصی دارد، لطفاً منطق آن را پیاده‌سازی کنید.
            // فعلاً یک لیست خالی برمی‌گردانیم تا خطای 404 برطرف شود.
            return Ok(new List<object>());
        }

        // متدهای نوشتن (Create, Update, Delete)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateActivityReportAttributeDto dto)
        {
            return Ok(await _commandService.CreateAsync(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateActivityReportAttributeDto dto)
        {
            await _commandService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _commandService.DeleteAsync(id);
            return NoContent();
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
    }
}