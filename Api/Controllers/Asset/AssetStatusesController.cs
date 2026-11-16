using Api.Configurations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Asset;
using Application.Services.Asset;

namespace Api.Controllers.Asset
{
    [ApiController]
    [Route("api/asset-statuses")]
    [Authorize]
    [ApiResultFilter]
    public class AssetStatusesController : ControllerBase
    {
        private readonly IAssetStatusService _service;

        public AssetStatusesController(IAssetStatusService service)
        {
            _service = service;
        }

        [HttpGet("by-asset/{assetId}")]
        public async Task<IActionResult> GetByAsset(int assetId)
        {
            return Ok(await _service.GetHistoryAsync(assetId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssetStatusDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }
    }
}
