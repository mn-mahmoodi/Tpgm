using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Application.Services;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Core.Entities.ActivityReport;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public class ActivityReportAttributeQueryService : BaseReadService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>, IActivityReportAttributeQueryService
    {
        public ActivityReportAttributeQueryService(
            IRepository<ActivityReportAttributeEntity, int> repo,
            IMapper mapper,
            ILogger<ActivityReportAttributeQueryService> logger)
            : base(repo, mapper, logger)
        {
        }

        public async Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId)
        {
            var entities = await _repository.Query()
                .AsNoTracking()
                .Where(a => a.Assignments.Any(x => x.ReportTypeId == reportTypeId && x.IsActive))
                .OrderBy(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive).Min(x => x.DisplayOrder))
                .Include(a => a.RequirementType)
                .Include(a => a.FieldType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive)).ThenInclude(x => x.Scope)
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive)).ThenInclude(x => x.ReportType)
                .Include(a => a.ChecklistAssignments).ThenInclude(ca => ca.MaintenanceChecklist)
                .ToListAsync();

            return _mapper.Map<List<ActivityReportAttributeDto>>(entities);
        }

        public async Task<List<ActivityReportAttributeDto>> GetByFilterAsync(ReportRequirementType? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds)
        {
            var query = _repository.Query().AsNoTracking();

            if (requirementTypeId.HasValue)
                query = query.Where(a => a.RequirementType == requirementTypeId.Value);
            if (scopeIds != null && scopeIds.Count > 0)
                query = query.Where(a => a.Assignments.Any(x => scopeIds.Contains(x.ScopeId)));
            if (unitNumber.HasValue)
                query = query.Where(a => a.UnitNumber == null || a.UnitNumber == unitNumber.Value);
            if (reportTypeIds != null && reportTypeIds.Count > 0)
                query = query.Where(a => a.Assignments.Any(x => reportTypeIds.Contains(x.ReportTypeId)));

            return await query
                .OrderBy(a => a.Assignments.OrderBy(x => x.DisplayOrder).Select(x => x.DisplayOrder).FirstOrDefault())
                .ThenBy(a => a.Id)
                .ProjectTo<ActivityReportAttributeDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public override async Task<IEnumerable<ActivityReportAttributeDto>> GetAllAsync()
        {
            return await base.GetAllAsync();
        }

        // ⭐ اضافه کردن پیاده‌سازی QueryAsync
        public override async Task<PagedResult<ActivityReportAttributeDto>> QueryAsync(QueryParameters parameters)
        {
            return await base.QueryAsync(parameters);
        }

    }
}