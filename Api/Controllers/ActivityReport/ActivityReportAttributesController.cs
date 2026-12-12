using Api.Configurations;
using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.ActivityReport;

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

    /// <summary>
    /// دریافت Attributes یک نوع گزارش
    /// </summary>
    [HttpGet("by-report-type/{reportTypeId:int}")]
    public async Task<ActionResult<IEnumerable<ActivityReportAttributeDto>>> GetByReportType(
        int reportTypeId)
    {
        var result = await _attributeService.GetByReportTypeAsync(reportTypeId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت Attributes الزامی
    /// </summary>
    [HttpGet("required")]
    public async Task<ActionResult<IEnumerable<ActivityReportAttributeDto>>> GetRequired()
    {
        var result = await _attributeService.GetRequiredAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت Attributes فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ActivityReportAttributeDto>>> GetActive()
    {
        var result = await _attributeService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت مقادیر ممکن برای یک Attribute
    /// </summary>
    [HttpGet("{id:int}/values")]
    public async Task<ActionResult<IEnumerable<string>>> GetPossibleValues(int id)
    {
        var result = await _attributeService.GetPossibleValuesAsync(id);
        return Ok(result);
    }
}
