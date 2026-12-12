using Api.Configurations;
using Application.DTOs.Asset;
using Application.Services.Asset;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset;

[ApiController]
[Route("api/asset-status-history")]
[Authorize]
[ApiResultFilter]
public class AssetStatusesController : ControllerBase
{
    private readonly IAssetStatusHistoryService _service;
    private readonly ILogger<AssetStatusesController> _logger;

    public AssetStatusesController(
        IAssetStatusHistoryService service,
        ILogger<AssetStatusesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// دریافت تاریخچه وضعیت یک دارایی
    /// </summary>
    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<IEnumerable<AssetStatusHistoryDto>>> GetHistoryByAsset(int assetId)
    {
        var result = await _service.GetHistoryAsync(assetId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت یک رکورد تاریخچه وضعیت
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetStatusHistoryDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// ایجاد تغییر وضعیت جدید برای دارایی
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AssetStatusHistoryDto>> Create([FromBody] CreateAssetStatusDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
