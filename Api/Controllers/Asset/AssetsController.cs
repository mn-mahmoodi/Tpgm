using Api.Controllers;
using Application.DTOs.Asset;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset
{
    [Route("api/assets")]
    public class AssetsController : BaseController<AssetEntity, AssetDto, AssetListDto, int>
    {
        private readonly IAssetService _assetService;

        public AssetsController(
            IAssetService service,
            ILogger<AssetsController> logger)
            : base(service, logger)
        {
            _assetService = service;
        }

        [HttpGet("by-asset-number/{assetNumber}")]
        public async Task<ActionResult<AssetDto>> GetByAssetNumber(string assetNumber)
        {
            var result = await _assetService.GetByAssetNumberAsync(assetNumber);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-barcode/{barcode}")]
        public async Task<ActionResult<AssetDto>> GetByBarcode(string barcode)
        {
            var result = await _assetService.GetByBarcodeAsync(barcode);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("by-catalog-item/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByCatalogItem(int catalogItemId)
        {
            var result = await _assetService.GetByCatalogItemAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("by-location/{locationId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByLocation(int locationId)
        {
            var result = await _assetService.GetByLocationAsync(locationId);
            return Ok(result);
        }

        [HttpGet("by-status/{status}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetByStatus(AssetStatus status)
        {
            var result = await _assetService.GetByStatusAsync(status);
            return Ok(result);
        }

        [HttpGet("available/{catalogItemId}")]
        public async Task<ActionResult<IEnumerable<AssetListDto>>> GetAvailable(int catalogItemId)
        {
            var result = await _assetService.GetAvailableAssetsAsync(catalogItemId);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<AssetListDto>>> Search([FromQuery] string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _assetService.SearchAsync(term, page, pageSize);
            return Ok(result);
        }
    }
}

