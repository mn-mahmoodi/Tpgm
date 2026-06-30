using Api.Configurations;
using Application.DTOs.Common;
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
        private readonly ILogger<SystemEnumsController> _logger;
        private readonly IMapper _mapper;

        public SystemEnumsController(
            IRepository<SystemEnumEntity, int> repository,
            ILogger<SystemEnumsController> logger,
            IMapper mapper)
        {
            _repository = repository;
            _logger = logger;
            _mapper = mapper;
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
        public async Task<ActionResult<SystemEnumDto>> Create([FromBody] SystemEnumDto systemEnumDto)
        {
            var entity = _mapper.Map<SystemEnumEntity>(systemEnumDto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, _mapper.Map<SystemEnumDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SystemEnumDto systemEnumDto)
        {
            if (id != systemEnumDto.Id)
                return BadRequest("ID mismatch");

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            _mapper.Map(systemEnumDto, existing);
            _repository.Update(existing);
            await _repository.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return NotFound();

            if (entity.IsSystem)
            {
                entity.IsActive = false;
                _repository.Update(entity);
            }
            else
            {
                _repository.Remove(entity);
            }

            await _repository.SaveChangesAsync();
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
