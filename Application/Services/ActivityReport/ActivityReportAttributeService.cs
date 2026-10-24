using Application.DTOs.ActivityReport;
using Application.Services;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public interface IActivityReportAttributeService : IService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>
    {
        // متد بهینه شده برای دریافت لیست فیلدهای پویای یک نوع گزارش
        Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId);
        Task<List<ActivityReportAttributeDto>> GetByFilterAsync(int? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds);
    }

    public class ActivityReportAttributeService : BaseService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>, IActivityReportAttributeService
    {
        private readonly IRepository<MaintenanceChecklistAssignmentEntity, int> _checklistAssignmentRepo;

        public ActivityReportAttributeService(
            IRepository<ActivityReportAttributeEntity, int> repo,
            IRepository<MaintenanceChecklistAssignmentEntity, int> checklistAssignmentRepo,
            IMapper mapper,
            ILogger<BaseService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>> logger)
            : base(repo, mapper, logger)
        {
            _checklistAssignmentRepo = checklistAssignmentRepo;
        }

        public async Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId)
        {
            // ۱. لود کردن موجودیت‌ها از دیتابیس (EF Core فقط کوئری ساده را اجرا می‌کند)
            var entities = await _repository.Query()
                .AsNoTracking()
                .Where(a => a.Assignments.Any(x => x.ReportTypeId == reportTypeId && x.IsActive))
                .OrderBy(a => a.Assignments
                    .Where(x => x.ReportTypeId == reportTypeId && x.IsActive)
                    .Min(x => x.DisplayOrder)) // ⭐ استفاده از Min (EF Core این را به SQL ترجمه می‌کند)
                .ThenBy(a => a.Id)
                .Include(a => a.RequirementType)
                .Include(a => a.FieldType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                // لود کردن Assignments با فیلتر مورد نیاز
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive))
                    .ThenInclude(x => x.Scope)
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive))
                    .ThenInclude(x => x.ReportType)
                // لود کردن چک‌لیست‌های متصل
                .Include(a => a.ChecklistAssignments)
                    .ThenInclude(ca => ca.MaintenanceChecklist)
                .ToListAsync(); // ⭐ اجرای کوئری در دیتابیس

            // ۲. مپ کردن در حافظه (AutoMapper اینجا هیچ محدودیتی ندارد)
            return _mapper.Map<List<ActivityReportAttributeDto>>(entities);
        }

        public async Task<List<ActivityReportAttributeDto>> GetByFilterAsync(
            int? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds)
        {
            var query = _repository.Query().AsNoTracking();

            if (requirementTypeId.HasValue)
                query = query.Where(a => a.RequirementTypeId == requirementTypeId.Value);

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

        // ... (متدهای CreateAsync، UpdateAsync و DeleteAsync بدون تغییر باقی می‌مانند)

        public override async Task<ActivityReportAttributeDto> CreateAsync(ActivityReportAttributeDto dto)
        {
            // Map from DTO, but since you have CreateDto, adjust if necessary
            var entity = _mapper.Map<ActivityReportAttributeEntity>(dto);
            entity.Assignments = BuildAssignmentsFromDto(dto.Assignments);

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return _mapper.Map<ActivityReportAttributeDto>(entity);
        }

        // ... (نیاز به بازنویسی متدهای مربوط به چک لیست دارید تا با مدل جدید هماهنگ شوند)

        private static List<ActivityReportAttributeAssignmentEntity> BuildAssignmentsFromDto(
            List<AttributeAssignmentDto>? assignments)
        {
            if (assignments == null || assignments.Count == 0)
                return new List<ActivityReportAttributeAssignmentEntity>();

            return assignments
                .GroupBy(x => new { x.ReportTypeId, x.ScopeId })
                .Select(g => g.OrderBy(x => x.DisplayOrder).First())
                .Select(x => new ActivityReportAttributeAssignmentEntity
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