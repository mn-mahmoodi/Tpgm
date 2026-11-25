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
            bool usePagination = parameters != null && (
                parameters.PageSize != 20 ||
                parameters.Page != 1 ||
                !string.IsNullOrEmpty(parameters.Search) ||
                !string.IsNullOrEmpty(parameters.Filter) ||
                !string.IsNullOrEmpty(parameters.Sort) ||
                !string.IsNullOrEmpty(parameters.Include));

            if (usePagination)
            {
                var result = await _queryService.QueryAsync(parameters!);
                return Ok(new ApiListResult<AssetListDto>(result.Items, result.Page, result.PageSize, result.TotalCount));
            }

            var allItems = (await _queryService.GetAllAsync()).ToList();
            return Ok(new ApiListResult<AssetListDto>(allItems, 1, allItems.Count, allItems.Count));
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _queryService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AssetCreateDto dto)
        {
            var result = await _commandService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AssetUpdateDto dto)
        {
            await _commandService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _commandService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
                    [FromQuery] string? term,
                    [FromQuery] string? search,
                    [FromQuery] int page = 1,
                    [FromQuery] int pageSize = 20,
                    [FromQuery] bool onlyActive = true)
        {
            var result = await _queryService.SearchAsync(term ?? search, page, pageSize, onlyActive);
            //return Ok(result);
            return Ok(new ApiListResult<AssetListDto>(result.Items, result.Page, result.PageSize, result.TotalCount));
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