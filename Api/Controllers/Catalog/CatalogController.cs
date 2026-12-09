// Api/Controllers/Catalog/CatalogController.cs
using Api.Configurations;
using Application.DTOs.Catalog;
using Application.Interfaces.Catalog;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Catalog
{
    [ApiController]
    [Route("api/catalogs")]
    [Authorize]
    [ApiResultFilter]
    public class CatalogController : ControllerBase
    {
        private readonly ICatalogQueryService _queryService;
        private readonly ICatalogCommandService _commandService;
        private readonly ICatalogOrchestratorService _orchestrator;
        private readonly ILogger<CatalogController> _logger;

        public CatalogController(
            ICatalogQueryService queryService,
            ICatalogCommandService commandService,
            ICatalogOrchestratorService orchestrator,
            ILogger<CatalogController> logger)
        {
            _queryService = queryService;
            _commandService = commandService;
            _orchestrator = orchestrator;
            _logger = logger;
        }

        // ═══════════════════════════ READ ═══════════════════════════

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
                return Ok(new ApiListResult<CatalogListDto>(
                    result.Items, result.Page, result.PageSize, result.TotalCount));
            }

            var all = (await _queryService.GetAllAsync()).ToList();
            return Ok(new ApiListResult<CatalogListDto>(all, 1, all.Count, all.Count));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _queryService.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("by-code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var result = await _queryService.GetByCodeAsync(code);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("by-category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var result = await _queryService.GetByCategoryAsync(categoryId);
            return Ok(result);
        }

        [HttpGet("by-entry-type/{type}")]
        public async Task<IActionResult> GetByEntryType(CatalogType type)
        {
            var result = await _queryService.GetByEntryTypeAsync(type);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _queryService.GetActiveItemsAsync();
            return Ok(result);
        }

        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var result = await _queryService.GetLowStockItemsAsync();
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? term,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _queryService.SearchAsync(term ?? search ?? string.Empty, page, pageSize);
            return Ok(new ApiListResult<CatalogListDto>(
                result.Items, result.Page, result.PageSize, result.TotalCount));
        }

        // ═══════════════════════════ WRITE ═══════════════════════════

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatalogCreateDto dto)
        {
            if (dto.CategoryId == 0)
                return BadRequest("CategoryId cannot be 0");

            var result = await _orchestrator.CreateWithSideEffectsAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CatalogUpdateDto dto)
        {
            if (dto.CategoryId == 0)
                return BadRequest("CategoryId cannot be 0");

            // مقادیر سند افتتاحیه از UpdateDto در دسترس نیستند؛ در صورت نیاز
            // InitialQuantity/InitialUnitCost/PrimaryWarehouseId را به CatalogUpdateDto اضافه کنید.
            await _orchestrator.UpdateWithSideEffectsAsync(
                id, dto,
                initialQuantity: dto.InitialQuantity,
                initialUnitCost: dto.InitialUnitCost,
                warehouseId: dto.PrimaryWarehouseId);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _commandService.DeleteAsync(id);
            return NoContent();
        }

        // ═══════════════════════════ Visibility / Active ═══════════════════════════

        [HttpPatch("{id:int}/visibility")]
        public async Task<IActionResult> SetVisibility(int id, [FromBody] VisibilityLevel visibility)
        {
            await _commandService.SetVisibilityAsync(id, visibility);
            return NoContent();
        }

        [HttpPatch("{id:int}/active")]
        public async Task<IActionResult> ToggleActive(int id, [FromBody] bool isActive)
        {
            await _commandService.ToggleActiveAsync(id, isActive);
            return NoContent();
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] CatalogLookupQuery query, CancellationToken ct)
        {
            var result = await _queryService.LookupAsync(query, ct);
            return Ok(new ApiListResult<CatalogLookupDto>(
                result.Items, result.Page, result.PageSize, result.TotalCount));
        }

        [HttpGet("lookup/{id:int}")]
        public async Task<IActionResult> GetLookupById(int id, CancellationToken ct)
        {
            var result = await _queryService.GetLookupByIdAsync(id, ct);
            return result == null ? NotFound() : Ok(result);
        }
    }
}