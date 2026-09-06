using Api.Controllers;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Warehouse
{
    [Route("api/categories")]
    public class CategoriesController : BaseController<CatalogCategoryEntity, WarehouseCatalogCategoryDto, WarehouseCatalogCategoryDto, int>
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(
            ICategoryService service,
            ILogger<CategoriesController> logger)
            : base(service, logger)
        {
            _categoryService = service;
        }


        [HttpGet("test")]
        public IActionResult TestAuth()
        {
            var user = User.Identity?.Name;
            var claims = User.Claims.Select(c => $"{c.Type}: {c.Value}");
            return Ok(new { user, claims });
        }


        [HttpGet("hierarchy")]
        public async Task<ActionResult<IEnumerable<WarehouseCatalogCategoryDto>>> GetHierarchy()
        {
            var result = await _categoryService.GetHierarchyAsync();
            return Ok(result);
        }

        [HttpGet("root")]
        public async Task<ActionResult<IEnumerable<WarehouseCatalogCategoryDto>>> GetRootCategories()
        {
            var result = await _categoryService.GetRootCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("{id}/children")]
        public async Task<ActionResult<IEnumerable<WarehouseCatalogCategoryDto>>> GetChildren(int id)
        {
            var result = await _categoryService.GetChildrenAsync(id);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<WarehouseCatalogCategoryDto>>> GetActive()
        {
            var result = await _categoryService.GetActiveCategoriesAsync();
            return Ok(result);
        }
    }
}

