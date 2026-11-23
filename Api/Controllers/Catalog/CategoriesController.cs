using Application.DTOs.Warehouse;
using Application.Interfaces.Catalog;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Catalog
{
    [Route("api/categories")]
    public class CategoriesController : BaseController<CatalogCategoryEntity, CatalogCategoryDto, CatalogCategoryDto, int>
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
        public async Task<ActionResult<IEnumerable<CatalogCategoryDto>>> GetHierarchy()
        {
            var result = await _categoryService.GetHierarchyAsync();
            return Ok(result);
        }

        [HttpGet("root")]
        public async Task<ActionResult<IEnumerable<CatalogCategoryDto>>> GetRootCategories()
        {
            var result = await _categoryService.GetRootCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("{id}/children")]
        public async Task<ActionResult<IEnumerable<CatalogCategoryDto>>> GetChildren(int id)
        {
            var result = await _categoryService.GetChildrenAsync(id);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CatalogCategoryDto>>> GetActive()
        {
            var result = await _categoryService.GetActiveCategoriesAsync();
            return Ok(result);
        }
    }
}

