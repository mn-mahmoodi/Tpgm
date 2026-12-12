using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/enums")]
[Authorize]
[ApiResultFilter]
public class EnumsController : ControllerBase
{
    private readonly IEnumLabelService _enumLabelService;
    private readonly ILogger<EnumsController> _logger;

    public EnumsController(
        IEnumLabelService enumLabelService,
        ILogger<EnumsController> logger)
    {
        _enumLabelService = enumLabelService;
        _logger = logger;
    }

    /// <summary>
    /// دریافت لیست تمام Enum ها با برچسب‌های فارسی
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EnumItemDto>>> GetAll()
    {
        var result = await _enumLabelService.GetAllEnumsAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت مقادیر یک Enum خاص با برچسب‌های فارسی
    /// </summary>
    [HttpGet("{enumName}")]
    public async Task<ActionResult<IEnumerable<EnumValueDto>>> GetByName(string enumName)
    {
        var result = await _enumLabelService.GetEnumValuesAsync(enumName);
        if (result == null || !result.Any())
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// دریافت برچسب فارسی برای یک مقدار Enum
    /// </summary>
    [HttpGet("{enumName}/{value}")]
    public async Task<ActionResult<string>> GetLabel(string enumName, string value)
    {
        var result = await _enumLabelService.GetEnumLabelAsync(enumName, value);
        if (string.IsNullOrEmpty(result))
            return NotFound();
        return Ok(result);
    }
}
