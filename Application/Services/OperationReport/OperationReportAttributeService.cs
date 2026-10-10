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
            int? requirementTypeId, List<int>? scopeIds, int? unitNumber,
            List<int>? reportTypeIds);
        // درخواست واحد: همه Attributeهای فعال یک نوع گزارش (همه Scopeها — بدون وابستگی به دپارتمان)
        Task<List<OperationReportAttributeDto>> GetByReportTypeAsync(int reportTypeId);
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

        private IQueryable<OperationReportAttributeEntity> BuildQuery()
        {
            return _repo.Query()
                .Include(a => a.RequirementType)
                .Include(a => a.FieldType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                .Include(a => a.Assignments).ThenInclude(x => x.Scope)
                .Include(a => a.Assignments).ThenInclude(x => x.ReportType)
                .Where(a => !a.IsDeleted);
        }

        public async Task<List<OperationReportAttributeDto>> GetByFilterAsync(
            int? requirementTypeId, List<int>? scopeIds, int? unitNumber,
            List<int>? reportTypeIds)
        {
            var query = BuildQuery();

            if (requirementTypeId.HasValue)
                query = query.Where(a => a.RequirementTypeId == requirementTypeId.Value);

            if (scopeIds != null && scopeIds.Count > 0)
                query = query.Where(a => a.Assignments.Any(x => scopeIds.Contains(x.ScopeId)));

            if (unitNumber.HasValue)
                query = query.Where(a => a.UnitNumber == null || a.UnitNumber == unitNumber.Value);

            if (reportTypeIds != null && reportTypeIds.Count > 0)
                query = query.Where(a => a.Assignments.Any(x => reportTypeIds.Contains(x.ReportTypeId)));

            var list = await query
                .OrderBy(a => a.Assignments.OrderBy(x => x.DisplayOrder).Select(x => x.DisplayOrder).FirstOrDefault())
                .ThenBy(a => a.Id)
                .ToListAsync();
            return _mapper.Map<List<OperationReportAttributeDto>>(list);
        }

        public async Task<List<OperationReportAttributeDto>> GetByReportTypeAsync(int reportTypeId)
        {
            var list = await BuildQuery()
                .Where(a => a.Assignments.Any(x => x.ReportTypeId == reportTypeId && x.IsActive))
                .OrderBy(a => a.Assignments
                    .Where(x => x.ReportTypeId == reportTypeId && x.IsActive)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => x.DisplayOrder)
                    .FirstOrDefault())
                .ThenBy(a => a.Assignments
                    .Where(x => x.ReportTypeId == reportTypeId && x.IsActive)
                    .OrderBy(x => x.ScopeId)
                    .Select(x => x.ScopeId)
                    .FirstOrDefault())
                .ThenBy(a => a.Id)
                .ToListAsync();
            return _mapper.Map<List<OperationReportAttributeDto>>(list);
        }

        public async Task<OperationReportAttributeDto?> GetByIdAsync(int id)
        {
            var entity = await BuildQuery()
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<OperationReportAttributeDto>(entity);
        }

        public async Task<OperationReportAttributeDto> CreateAsync(CreateOperationReportAttributeDto dto)
        {
            var entity = _mapper.Map<OperationReportAttributeEntity>(dto);

            entity.Assignments = BuildAssignments(dto.Assignments);

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<OperationReportAttributeDto> UpdateAsync(int id, CreateOperationReportAttributeDto dto)
        {
            var entity = await _repo.Query()
                .Include(a => a.Assignments)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);

            // حذف کل انتساب‌های قبلی در یک SaveChanges (تا با ایندکس یکتا تداخل نکند)
            entity.Assignments.Clear();
            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            // درج مجموعه جدید انتساب‌ها
            foreach (var assignment in BuildAssignments(dto.Assignments))
                entity.Assignments.Add(assignment);

            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to reload");
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(a => a.Assignments)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null) throw new NotFoundException();

            // ⚠️ انحراف از مشخصات: ستون IsActive دیگر روی Attribute نیست و به انتساب منتقل شده،
            // بنابراین حذف نرم روی خود Attribute (IsDeleted) و انتساب‌هایش انجام می‌شود.
            entity.IsDeleted = true;
            foreach (var assignment in entity.Assignments)
                assignment.IsDeleted = true;

            _repo.Update(entity);
            await _repo.SaveChangesAsync();
        }

        private static List<OperationReportAttributeAssignmentEntity> BuildAssignments(
            List<CreateAttributeAssignmentDto>? assignments)
        {
            if (assignments == null || assignments.Count == 0)
                return new List<OperationReportAttributeAssignmentEntity>();

            return assignments
                .GroupBy(x => new { x.ReportTypeId, x.ScopeId })
                .Select(g => g.OrderBy(x => x.DisplayOrder).First())
                .Select(x => new OperationReportAttributeAssignmentEntity
                {
                    ReportTypeId = x.ReportTypeId,
                    ScopeId = x.ScopeId,
                    DisplayGroup = x.DisplayGroup,
                    DisplayOrder = x.DisplayOrder,
                    IsActive = x.IsActive,
                    VisibilityConditionJson = x.VisibilityConditionJson,
                    Remarks = x.Remarks,
                    GridCols = x.GridCols,
                    GridRows = x.GridRows,
                    GridBreakBefore = x.GridBreakBefore,
                    GridMobileFullWidth = x.GridMobileFullWidth,
                    GridOrder = x.GridOrder
                })
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.ScopeId)
                .ToList();
        }
    }
}
