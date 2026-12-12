using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/maintenance-event-types")]
[Authorize]
[ApiResultFilter]
public class MaintenanceEventTypesController : BaseController<MaintenanceEventTypeEntity, MaintenanceEventTypeDto, MaintenanceEventTypeDto, int>
{
    private readonly IMaintenanceEventTypeService _eventTypeService;

    public MaintenanceEventTypesController(
        IMaintenanceEventTypeService eventTypeService,
        ILogger<MaintenanceEventTypesController> logger)
        : base(eventTypeService, logger)
    {
        _eventTypeService = eventTypeService;
    }

    /// <summary>
    /// دریافت انواع رویدادهای نگهداری فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<MaintenanceEventTypeDto>>> GetActive()
    {
        var result = await _eventTypeService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت نوع رویداد بر اساس کد
    /// </summary>
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<MaintenanceEventTypeDto>> GetByCode(string code)
    {
        var result = await _eventTypeService.GetByCodeAsync(code);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
}
