using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/system-enums")]
[Authorize]
[ApiResultFilter]
public class SystemEnumsController : BaseController<SystemEnumEntity, SystemEnumDto, SystemEnumDto, int>
{
    private readonly ISystemEnumService _systemEnumService;

    public SystemEnumsController(
        ISystemEnumService systemEnumService,
        ILogger<SystemEnumsController> logger)
        : base(systemEnumService, logger)
    {
        _systemEnumService = systemEnumService;
    }

    /// <summary>
    /// دریافت Enum ها بر اساس دسته‌بندی
    /// </summary>
    [HttpGet("by-category/{category}")]
    public async Task<ActionResult<IEnumerable<SystemEnumDto>>> GetByCategory(string category)
    {
        var result = await _systemEnumService.GetByCategoryAsync(category);
        return Ok(result);
    }

    /// <summary>
    /// دریافت Enum ها فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<SystemEnumDto>>> GetActive()
    {
        var result = await _systemEnumService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت یک Enum بر اساس کد
    /// </summary>
    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<SystemEnumDto>> GetByCode(string code)
    {
        var result = await _systemEnumService.GetByCodeAsync(code);
        if (result == null)
            return NotFound();
        return Ok(result);
    }
}
