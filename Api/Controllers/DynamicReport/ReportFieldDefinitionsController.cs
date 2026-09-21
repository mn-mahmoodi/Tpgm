using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.DynamicReport
{
    [Route("api/report-field-definitions")]
    public class ReportFieldDefinitionsController : ControllerBase
    {
        private readonly IRepository<ReportFieldDefinitionEntity, int> _repo;

        public ReportFieldDefinitionsController(IRepository<ReportFieldDefinitionEntity, int> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetFields(
            [FromQuery] int? scopeId,
            [FromQuery] int? unitNumber,
            [FromQuery] string? displayGroup)
        {
            var query = _repo.Query()
                .Include(f => f.FieldType)
                .Include(f => f.Scope)
                .Where(f => f.IsActive);

            if (scopeId.HasValue)
                query = query.Where(f => f.ScopeId == scopeId.Value);

            if (unitNumber.HasValue)
                query = query.Where(f => f.UnitNumber == null || f.UnitNumber == unitNumber.Value);

            if (!string.IsNullOrEmpty(displayGroup))
                query = query.Where(f => f.DisplayGroup == displayGroup);

            var fields = await query.OrderBy(f => f.DisplayOrder).ToListAsync();

            var result = fields.Select(f => new ReportFieldDefinitionDto
            {
                Id = f.Id,
                FieldKey = f.FieldKey,
                Title = f.Title,
                Description = f.Description,
                FieldTypeId = f.FieldTypeId,
                FieldTypeName = f.FieldType?.Title,
                ScopeId = f.ScopeId,
                ScopeName = f.Scope?.Title,
                UnitNumber = f.UnitNumber,
                IsRequired = f.IsRequired,
                IsReadOnly = f.IsReadOnly,
                DefaultValue = f.DefaultValue,
                Unit = f.Unit,
                MinValue = f.MinValue,
                MaxValue = f.MaxValue,
                Step = f.Step,
                MaxLength = f.MaxLength,
                EnumTypeName = f.EnumTypeName,
                AllowMultipleValues = f.AllowMultipleValues,
                VisibilityConditionJson = f.VisibilityConditionJson,
                DisplayOrder = f.DisplayOrder,
                DisplayGroup = f.DisplayGroup,
                IsActive = f.IsActive
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var f = await _repo.Query()
                .Include(x => x.FieldType)
                .Include(x => x.Scope)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (f == null) return NotFound();

            return Ok(new ReportFieldDefinitionDto
            {
                Id = f.Id,
                FieldKey = f.FieldKey,
                Title = f.Title,
                Description = f.Description,
                FieldTypeId = f.FieldTypeId,
                FieldTypeName = f.FieldType?.Title,
                ScopeId = f.ScopeId,
                ScopeName = f.Scope?.Title,
                UnitNumber = f.UnitNumber,
                IsRequired = f.IsRequired,
                IsReadOnly = f.IsReadOnly,
                DefaultValue = f.DefaultValue,
                Unit = f.Unit,
                MinValue = f.MinValue,
                MaxValue = f.MaxValue,
                Step = f.Step,
                MaxLength = f.MaxLength,
                EnumTypeName = f.EnumTypeName,
                AllowMultipleValues = f.AllowMultipleValues,
                VisibilityConditionJson = f.VisibilityConditionJson,
                DisplayOrder = f.DisplayOrder,
                DisplayGroup = f.DisplayGroup,
                IsActive = f.IsActive
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReportFieldDefinitionDto dto)
        {
            var entity = new ReportFieldDefinitionEntity
            {
                FieldKey = dto.FieldKey,
                Title = dto.Title,
                Description = dto.Description,
                FieldTypeId = dto.FieldTypeId,
                ScopeId = dto.ScopeId,
                UnitNumber = dto.UnitNumber,
                IsRequired = dto.IsRequired,
                IsReadOnly = dto.IsReadOnly,
                DefaultValue = dto.DefaultValue,
                Unit = dto.Unit,
                MinValue = dto.MinValue,
                MaxValue = dto.MaxValue,
                Step = dto.Step,
                MaxLength = dto.MaxLength,
                EnumTypeName = dto.EnumTypeName,
                AllowMultipleValues = dto.AllowMultipleValues,
                VisibilityConditionJson = dto.VisibilityConditionJson,
                DisplayOrder = dto.DisplayOrder,
                DisplayGroup = dto.DisplayGroup,
                IsActive = true
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            dto.Id = entity.Id;
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ReportFieldDefinitionDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.FieldKey = dto.FieldKey;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.FieldTypeId = dto.FieldTypeId;
            entity.ScopeId = dto.ScopeId;
            entity.UnitNumber = dto.UnitNumber;
            entity.IsRequired = dto.IsRequired;
            entity.IsReadOnly = dto.IsReadOnly;
            entity.DefaultValue = dto.DefaultValue;
            entity.Unit = dto.Unit;
            entity.MinValue = dto.MinValue;
            entity.MaxValue = dto.MaxValue;
            entity.Step = dto.Step;
            entity.MaxLength = dto.MaxLength;
            entity.EnumTypeName = dto.EnumTypeName;
            entity.AllowMultipleValues = dto.AllowMultipleValues;
            entity.VisibilityConditionJson = dto.VisibilityConditionJson;
            entity.DisplayOrder = dto.DisplayOrder;
            entity.DisplayGroup = dto.DisplayGroup;

            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActive = false;
            await _repo.SaveChangesAsync();

            return Ok();
        }
    }
}
