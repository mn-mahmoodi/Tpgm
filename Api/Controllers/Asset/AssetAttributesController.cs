using Api.Configurations;
using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset;

[ApiController]
[Route("api/asset-attributes")]
[Authorize]
[ApiResultFilter]
public class AssetAttributesController : BaseController<Core.Entities.AssetAttributeEntity, AssetAttributeDto, AssetAttributeDto, int>
{
    private readonly IAssetAttributeService _service;

    public AssetAttributesController(
        IAssetAttributeService service,
        ILogger<AssetAttributesController> logger)
        : base(service, logger)
    {
        _service = service;
    }

    /// <summary>
    /// دریافت ویژگی‌های یک دارایی
    /// </summary>
    [HttpGet("by-asset/{assetId:int}")]
    public async Task<ActionResult<IEnumerable<AssetAttributeDto>>> GetByAsset(int assetId)
    {
        var result = await _service.GetByAssetAsync(assetId);
        return Ok(result);
    }

    /// <summary>
    /// دریافت ویژگی‌ها براساس نوع ویژگی
    /// </summary>
    [HttpGet("by-attribute-type/{attributeTypeId:int}")]
    public async Task<ActionResult<IEnumerable<AssetAttributeDto>>> GetByAttributeType(int attributeTypeId)
    {
        var result = await _service.GetByAttributeTypeAsync(attributeTypeId);
        return Ok(result);
    }
}
