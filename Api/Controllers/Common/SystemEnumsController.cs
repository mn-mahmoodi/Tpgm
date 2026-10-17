using Api.Configurations;
using Application.DTOs.Common;
using Application.Interfaces.System;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.Common
{
    [ApiController]
    [Route("api/system-enums")]
    [Authorize]
    [ApiResultFilter]
    public class SystemEnumsController : ControllerBase
    {
        private readonly IRepository<SystemEnumEntity, int> _repository;
        private readonly ISystemEnumQueryService _queryService;
        private readonly ISystemEnumCommandService _commandService;
        private readonly ILogger<SystemEnumsController> _logger;
        private readonly IMapper _mapper;

        public SystemEnumsController(
            IRepository<SystemEnumEntity, int> repository,
            ISystemEnumQueryService queryService,
            ISystemEnumCommandService commandService,
            ILogger<SystemEnumsController> logger,
            IMapper mapper)
        {
            _repository = repository;
            _queryService = queryService;
            _commandService = commandService;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("tree")]
        public async Task<ActionResult<List<SystemEnumTreeDto>>> GetTree([FromQuery] int? parentId, [FromQuery] bool includeInactive = false)
        {
            var result = await _queryService.GetTreeAsync(parentId, includeInactive);
            return Ok(result);
        }

        [HttpGet("flat")]
        public async Task<ActionResult<List<SystemEnumDetailDto>>> GetFlat([FromQuery] int? parentId, [FromQuery] bool includeInactive = false)
        {
            var result = await _queryService.GetFlatAsync(parentId, includeInactive);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SystemEnumDto>>> GetAll()
        {
            var result = await _repository.Query()
                .AsNoTracking()
                .Where(e => e.ParentId == null)
                .Include(e => e.Children)
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();
            return Ok(_mapper.Map<List<SystemEnumDto>>(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SystemEnumDto>> GetById(int id)
        {
            var result = await _repository.Query()
                .AsNoTracking()
                .Include(e => e.Children)
                .Include(e => e.Parent)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (result == null)
                return NotFound();
            return Ok(_mapper.Map<SystemEnumDto>(result));
        }

        [HttpGet("by-type/{typeCode}")]
        public async Task<ActionResult<SystemEnumDto>> GetByType(string typeCode)
        {
            var result = await _repository.Query()
                .Where(e => e.Name == typeCode && e.ParentId == null)
                .Include(e => e.Children.OrderBy(c => c.DisplayOrder))
                .FirstOrDefaultAsync();

            if (result == null)
                return NotFound($"Enum type '{typeCode}' not found");

            return Ok(_mapper.Map<SystemEnumDto>(result));
        }

        [HttpGet("by-type/{typeCode}/values")]
        public async Task<ActionResult<IEnumerable<SystemEnumDto>>> GetValuesByType(string typeCode)
        {
            var parent = await _repository.Query()
                .Where(e => e.Name == typeCode && e.ParentId == null)
                .FirstOrDefaultAsync();

            if (parent == null)
                return NotFound($"Enum type '{typeCode}' not found");

            var values = await _repository.Query()
                .Where(e => e.ParentId == parent.Id && e.IsActive)
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();

            return Ok(_mapper.Map<List<SystemEnumDto>>(values));
        }

        [HttpGet("by-code/{typeCode}/{valueCode}")]
        public async Task<ActionResult<SystemEnumDto>> GetByCode(string typeCode, string valueCode)
        {
            var parent = await _repository.Query()
                .Where(e => e.Name == typeCode && e.ParentId == null)
                .FirstOrDefaultAsync();

            if (parent == null)
                return NotFound($"Enum type '{typeCode}' not found");

            var result = await _repository.Query()
                .FirstOrDefaultAsync(e => e.ParentId == parent.Id && e.Name == valueCode);

            if (result == null)
                return NotFound($"Enum value '{valueCode}' not found in type '{typeCode}'");
            return Ok(_mapper.Map<SystemEnumDto>(result));
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllTypes()
        {
            var types = await _repository.Query()
                .Where(e => e.ParentId == null)
                .Select(e => e.Code)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
            return Ok(types);
        }

        [HttpPost]
        public async Task<ActionResult<SystemEnumDetailDto>> Create([FromBody] CreateSystemEnumDto dto)
        {
            var result = await _commandService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SystemEnumDetailDto>> Update(int id, [FromBody] UpdateSystemEnumDto dto)
        {
            var result = await _commandService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _commandService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<SystemEnumDto>>> GetActive()
        {
            var result = await _repository.Query()
                .Where(e => e.IsActive && e.ParentId == null)
                .Include(e => e.Children.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder))
                .OrderBy(e => e.DisplayOrder)
                .ToListAsync();
            return Ok(_mapper.Map<List<SystemEnumDto>>(result));
        }
    }
}
