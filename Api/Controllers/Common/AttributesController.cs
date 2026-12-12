using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.Common;
using Core.Entities;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common;

[ApiController]
[Route("api/attributes")]
[Authorize]
[ApiResultFilter]
public class AttributesController : BaseController<AttributeEntity, AttributeDto, AttributeDto, int>
{
    private readonly IAttributeService _attributeService;

    public AttributesController(
        IAttributeService attributeService,
        ILogger<AttributesController> logger)
        : base(attributeService, logger)
    {
        _attributeService = attributeService;
    }

    /// <summary>
    /// دریافت Attributes بر اساس نوع موجودیت
    /// </summary>
    [HttpGet("by-entity-type/{entityType}")]
    public async Task<ActionResult<IEnumerable<AttributeDto>>> GetByEntityType(string entityType)
    {
        var result = await _attributeService.GetByEntityTypeAsync(entityType);
        return Ok(result);
    }

    /// <summary>
    /// دریافت Attributes فعال
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<AttributeDto>>> GetActive()
    {
        var result = await _attributeService.GetActiveAsync();
        return Ok(result);
    }

    /// <summary>
    /// دریافت مقادیر ممکن برای یک Attribute
    /// </summary>
    [HttpGet("{id:int}/values")]
    public async Task<ActionResult<IEnumerable<string>>> GetPossibleValues(int id)
    {
        var result = await _attributeService.GetPossibleValuesAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// بررسی اینکه یک مقدار برای Attribute معتبر است
    /// </summary>
    [HttpGet("{id:int}/validate")]
    public async Task<ActionResult<bool>> ValidateValue(
        int id,
        [FromQuery] string value)
    {
        var result = await _attributeService.ValidateValueAsync(id, value);
        return Ok(result);
    }
}
