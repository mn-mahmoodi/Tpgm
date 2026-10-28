using Api.Configurations;
using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Asset
{
    [ApiController]
    [Route("api/assets")]
    [Authorize]
    [ApiResultFilter]
    public class AssetsController : ControllerBase // ⭐ تغییر به ControllerBase
    {
        private readonly IAssetCommandService _commandService;
        private readonly IAssetQueryService _queryService;

        public AssetsController(
            IAssetCommandService commandService,
            IAssetQueryService queryService)
        {
            _commandService = commandService;
            _queryService = queryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters? parameters = null)
        {
            if (parameters != null && (!string.IsNullOrEmpty(parameters.Filter) || parameters.Page > 1))
            {
                var result = await _queryService.QueryAsync(parameters);
                return Ok(new ApiListResult<AssetListDto>(result.Items, result.Page, result.PageSize, result.TotalCount));
            }
            var allItems = await _queryService.GetAllAsync();
            var itemsList = allItems.ToList();
            return Ok(new ApiListResult<AssetListDto>(itemsList, 1, itemsList.Count, itemsList.Count));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _queryService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AssetDto dto)
        {
            var result = await _commandService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AssetDto dto)
        {
            await _commandService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _commandService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("{assetId}/location-history")]
        public async Task<IActionResult> GetLocationHistory(int assetId)
        {
            var result = await _queryService.GetLocationHistoryAsync(assetId);
            return Ok(result);
        }
        // سایر متدهای اختصاصی شما (مانند inherited-image، revert-image و ...)
        // به همان شکل قبلی با استفاده از سرویس‌های تزریق شده در اینجا قرار می‌گیرند.
    }
}