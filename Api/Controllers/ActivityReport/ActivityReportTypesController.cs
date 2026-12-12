using Api.Configurations;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Application.Services.ActivityReport;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport;

[ApiController]
[Route("api/activity-report-types")]
[Authorize]
[ApiResultFilter]
public class ActivityReportTypesController : BaseController<ActivityReportTypeEntity, ActivityReportTypeDto, ActivityReportTypeDto, int>
{
    private readonly IActivityReportTypeService _typeService;

    public ActivityReportTypesController(
        IActivityReportTypeService typeService,
        ILogger<ActivityReportTypesController> logger)
        : base(typeService, logger)
    {
        _typeService = typeService;
    }

    /// <summary>
    /// دریافت انواع گزارش‌های فعالیت فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ActivityReportTypeDto>>> GetActive()
    {
        var result = await _typeService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت نوع گزارش بر اساس کد
    /// </summary>
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<ActivityReportTypeDto>> GetByCode(string code)
    {
        var result = await _typeService.GetByCodeAsync(code);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// دریافت Attributes یک نوع گزارش
    /// </summary>
    [HttpGet("{id:int}/attributes")]
    public async Task<ActionResult<IEnumerable<ActivityReportAttributeDto>>> GetAttributes(int id)
    {
        var result = await _typeService.GetAttributesAsync(id);
        return Ok(result);
    }
}
