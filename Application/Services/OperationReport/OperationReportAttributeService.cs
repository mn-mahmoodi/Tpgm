using AutoMapper;
using Application.DTOs.OperationReport;
using Core.Entities.OperationReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.OperationReport
{
    public interface IOperationReportAttributeService
    {
        Task<List<OperationReportAttributeDto>> GetByFilterAsync(
            int? requirementTypeId, int? scopeId, int? unitNumber,
            int? reportTypeId, int? departmentId);
        Task<OperationReportAttributeDto?> GetByIdAsync(int id);
        Task<OperationReportAttributeDto> CreateAsync(CreateOperationReportAttributeDto dto);
        Task<OperationReportAttributeDto> UpdateAsync(int id, CreateOperationReportAttributeDto dto);
        Task DeleteAsync(int id);
    }

    public class OperationReportAttributeService : IOperationReportAttributeService
    {
        private readonly IRepository<OperationReportAttributeEntity, int> _repo;
        private readonly IMapper _mapper;

        public OperationReportAttributeService(
            IRepository<OperationReportAttributeEntity, int> repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<OperationReportAttributeDto>> GetByFilterAsync(
            int? requirementTypeId, int? scopeId, int? unitNumber,
            int? reportTypeId, int? departmentId)
        {
            var query = _repo.Query()
                .Include(a => a.RequirementType)
                .Include(a => a.Scope)
                .Include(a => a.FieldType)
                .Include(a => a.VisitType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.ReportType)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                .Where(a => a.IsActive);

            if (requirementTypeId.HasValue)
                query = query.Where(a => a.RequirementTypeId == requirementTypeId.Value);
            if (scopeId.HasValue)
                query = query.Where(a => a.ScopeId == scopeId.Value);
            if (unitNumber.HasValue)
                query = query.Where(a => a.UnitNumber == null || a.UnitNumber == unitNumber.Value);
            if (reportTypeId.HasValue)
                query = query.Where(a => a.ReportTypeId == null || a.ReportTypeId == reportTypeId.Value);
            if (departmentId.HasValue)
                query = query.Where(a => a.DepartmentId == null || a.DepartmentId == departmentId.Value);

            var list = await query.OrderBy(a => a.DisplayOrder).ToListAsync();
            return _mapper.Map<List<OperationReportAttributeDto>>(list);
        }

        public async Task<OperationReportAttributeDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(a => a.RequirementType)
                .Include(a => a.Scope)
                .Include(a => a.FieldType)
                .Include(a => a.VisitType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.ReportType)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<OperationReportAttributeDto>(entity);
        }

        public async Task<OperationReportAttributeDto> CreateAsync(CreateOperationReportAttributeDto dto)
        {
            var entity = _mapper.Map<OperationReportAttributeEntity>(dto);
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<OperationReportAttributeDto> UpdateAsync(int id, CreateOperationReportAttributeDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);
            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to reload");
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            entity.IsActive = false;
            _repo.Update(entity);
            await _repo.SaveChangesAsync();
        }
    }
}
