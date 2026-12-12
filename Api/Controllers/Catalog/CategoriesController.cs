using Api.Configurations;
using Application.DTOs.Catalog;
using Application.Interfaces.Catalog;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Catalog;

[ApiController]
[Route("api/categories")]
[Authorize]
[ApiResultFilter]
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

    [HttpGet("{id:int}/children")]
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
