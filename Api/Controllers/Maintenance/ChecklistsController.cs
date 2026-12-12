using Api.Configurations;
using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Maintenance;

[ApiController]
[Route("api/checklists")]
[Authorize]
[ApiResultFilter]
public class ChecklistsController : BaseController<ChecklistEntity, ChecklistDto, ChecklistDto, int>
{
    private readonly IChecklistService _checklistService;

    public ChecklistsController(
        IChecklistService checklistService,
        ILogger<ChecklistsController> logger)
        : base(checklistService, logger)
    {
        _checklistService = checklistService;
    }

    /// <summary>
    /// دریافت Checklists فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<ChecklistDto>>> GetActive()
    {
        var result = await _checklistService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت Checklists بر اساس نوع نگهداری
    /// </summary>
    [HttpGet("by-maintenance-type/{maintenanceType}")]
    public async Task<ActionResult<IEnumerable<ChecklistDto>>> GetByMaintenanceType(
        string maintenanceType)
    {
        var result = await _checklistService.GetByMaintenanceTypeAsync(maintenanceType);
        return Ok(result);
    }

    /// <summary>
    /// دریافت Checklists برای یک دارایی
    /// </summary>
    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<IEnumerable<ChecklistDto>>> GetByAsset(int assetId)
    {
        var result = await _checklistService.GetByAssetAsync(assetId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت Items یک Checklist
    /// </summary>
    [HttpGet("{id:int}/items")]
    public async Task<ActionResult<IEnumerable<ChecklistItemDto>>> GetItems(int id)
    {
        var result = await _checklistService.GetItemsAsync(id);
        return Ok(result);
    }
}
