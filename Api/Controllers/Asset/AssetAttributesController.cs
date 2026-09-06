using Api.Controllers;
using Application.DTOs.Asset;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset
{
    [Route("api/asset-attributes")]
    public class AssetAttributesController : BaseController<AssetAttributeEntity, AssetAttributeDto, AssetAttributeDto, int>
    {
        private readonly IAssetAttributeService _assetAttributeService;

        public AssetAttributesController(
            IAssetAttributeService service,
            ILogger<AssetAttributesController> logger)
            : base(service, logger)
        {
            _assetAttributeService = service;
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AssetAttributeDto>>> GetByAsset(int assetId)
        {
            var result = await _assetAttributeService.GetByAssetAsync(assetId);
            return Ok(result);
        }

        [HttpGet("by-type/{attributeTypeId}")]
        public async Task<ActionResult<IEnumerable<AssetAttributeDto>>> GetByType(int attributeTypeId)
        {
            var result = await _assetAttributeService.GetByAttributeTypeAsync(attributeTypeId);
            return Ok(result);
        }
    }
}