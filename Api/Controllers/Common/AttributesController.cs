using Api.Controllers;
using Application.DTOs.Common;
using Application.Interfaces.Warehouse;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Common
{
    [Route("api/attributes")]
    public class AttributesController : BaseController<AttributeEntity, AttributeDto, AttributeDto, int>
    {
        private readonly IAttributeService _attributeService;

        public AttributesController(
            IAttributeService service,
            ILogger<AttributesController> logger)
            : base(service, logger)
        {
            _attributeService = service;
        }

        [HttpGet("by-group/{group}")]
        public async Task<ActionResult<IEnumerable<AttributeDto>>> GetByGroup(string group)
        {
            var result = await _attributeService.GetByGroupAsync(group);
            return Ok(result);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<AttributeDto>>> GetActive()
        {
            var result = await _attributeService.GetActiveAttributesAsync();
            return Ok(result);
        }

        [HttpGet("searchable")]
        public async Task<ActionResult<IEnumerable<AttributeDto>>> GetSearchable()
        {
            var result = await _attributeService.GetSearchableAttributesAsync();
            return Ok(result);
        }

        [HttpGet("filterable")]
        public async Task<ActionResult<IEnumerable<AttributeDto>>> GetFilterable()
        {
            var result = await _attributeService.GetFilterableAttributesAsync();
            return Ok(result);
        }
    }
}

