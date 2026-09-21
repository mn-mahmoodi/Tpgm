using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers.DynamicReport
{
    [Route("api/report-activity-definitions")]
    public class ReportActivityDefinitionsController : ControllerBase
    {
        private readonly IRepository<ReportActivityDefinitionEntity, int> _repo;

        public ReportActivityDefinitionsController(IRepository<ReportActivityDefinitionEntity, int> repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetActivities(
            [FromQuery] int? scopeId,
            [FromQuery] int? unitNumber)
        {
            var query = _repo.Query()
                .Include(a => a.ActivityType)
                .Include(a => a.Scope)
                .Where(a => a.IsActive);

            if (scopeId.HasValue)
                query = query.Where(a => a.ScopeId == scopeId.Value);

            if (unitNumber.HasValue)
                query = query.Where(a => a.UnitNumber == null || a.UnitNumber == unitNumber.Value);

            var activities = await query.OrderBy(a => a.DisplayOrder).ToListAsync();

            var result = activities.Select(a => new ReportActivityDefinitionDto
            {
                Id = a.Id,
                ActivityKey = a.ActivityKey,
                Title = a.Title,
                Description = a.Description,
                ActivityTypeId = a.ActivityTypeId,
                ActivityTypeName = a.ActivityType?.Title,
                Icon = a.Icon,
                ScopeId = a.ScopeId,
                ScopeName = a.Scope?.Title,
                UnitNumber = a.UnitNumber,
                RequiresPerformedFlag = a.RequiresPerformedFlag,
                RequiresNote = a.RequiresNote,
                RequiresDuration = a.RequiresDuration,
                RequiresNumericValue = a.RequiresNumericValue,
                NumericFieldLabel = a.NumericFieldLabel,
                NumericFieldUnit = a.NumericFieldUnit,
                DisplayOrder = a.DisplayOrder,
                DisplayGroup = a.DisplayGroup,
                IsActive = a.IsActive
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var a = await _repo.Query()
                .Include(x => x.ActivityType)
                .Include(x => x.Scope)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (a == null) return NotFound();

            return Ok(new ReportActivityDefinitionDto
            {
                Id = a.Id,
                ActivityKey = a.ActivityKey,
                Title = a.Title,
                Description = a.Description,
                ActivityTypeId = a.ActivityTypeId,
                ActivityTypeName = a.ActivityType?.Title,
                Icon = a.Icon,
                ScopeId = a.ScopeId,
                ScopeName = a.Scope?.Title,
                UnitNumber = a.UnitNumber,
                RequiresPerformedFlag = a.RequiresPerformedFlag,
                RequiresNote = a.RequiresNote,
                RequiresDuration = a.RequiresDuration,
                RequiresNumericValue = a.RequiresNumericValue,
                NumericFieldLabel = a.NumericFieldLabel,
                NumericFieldUnit = a.NumericFieldUnit,
                DisplayOrder = a.DisplayOrder,
                DisplayGroup = a.DisplayGroup,
                IsActive = a.IsActive
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReportActivityDefinitionDto dto)
        {
            var entity = new ReportActivityDefinitionEntity
            {
                ActivityKey = dto.ActivityKey,
                Title = dto.Title,
                Description = dto.Description,
                ActivityTypeId = dto.ActivityTypeId,
                Icon = dto.Icon,
                ScopeId = dto.ScopeId,
                UnitNumber = dto.UnitNumber,
                RequiresPerformedFlag = dto.RequiresPerformedFlag,
                RequiresNote = dto.RequiresNote,
                RequiresDuration = dto.RequiresDuration,
                RequiresNumericValue = dto.RequiresNumericValue,
                NumericFieldLabel = dto.NumericFieldLabel,
                NumericFieldUnit = dto.NumericFieldUnit,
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
        public async Task<IActionResult> Update(int id, [FromBody] ReportActivityDefinitionDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.ActivityKey = dto.ActivityKey;
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.ActivityTypeId = dto.ActivityTypeId;
            entity.Icon = dto.Icon;
            entity.ScopeId = dto.ScopeId;
            entity.UnitNumber = dto.UnitNumber;
            entity.RequiresPerformedFlag = dto.RequiresPerformedFlag;
            entity.RequiresNote = dto.RequiresNote;
            entity.RequiresDuration = dto.RequiresDuration;
            entity.RequiresNumericValue = dto.RequiresNumericValue;
            entity.NumericFieldLabel = dto.NumericFieldLabel;
            entity.NumericFieldUnit = dto.NumericFieldUnit;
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
