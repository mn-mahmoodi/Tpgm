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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.ActivityReport
{
    public interface IActivityReportAttributeService : IService<ActivityReportAttributeEntity, ActivityReportAttributeDto, ActivityReportAttributeDto, int>
    {
        // متد بهینه شده برای دریافت لیست فیلدهای پویای یک نوع گزارش
        Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId);
        Task<List<ActivityReportAttributeDto>> GetByFilterAsync(ReportRequirementType? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds);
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
            var entities = await _repository.Query()
                .AsNoTracking()
                .Where(a => a.Assignments.Any(x => x.ReportTypeId == reportTypeId && x.IsActive))
                .OrderBy(a => a.Assignments
                    .Where(x => x.ReportTypeId == reportTypeId && x.IsActive)
                    .Min(x => x.DisplayOrder))
                .ThenBy(a => a.Id)
                .Include(a => a.RequirementType)
                .Include(a => a.FieldType)
                .Include(a => a.MaintenanceActivity)
                .Include(a => a.Department)
                .Include(a => a.Asset)
                .Include(a => a.AllowedStatus)
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive))
                    .ThenInclude(x => x.Scope)
                .Include(a => a.Assignments.Where(x => x.ReportTypeId == reportTypeId && x.IsActive))
                    .ThenInclude(x => x.ReportType)
                .Include(a => a.ChecklistAssignments)
                    .ThenInclude(ca => ca.MaintenanceChecklist)
                .ToListAsync();

            return _mapper.Map<List<ActivityReportAttributeDto>>(entities);
        }

        public async Task<List<ActivityReportAttributeDto>> GetByFilterAsync(
            ReportRequirementType? requirementTypeId, List<int>? scopeIds, int? unitNumber, List<int>? reportTypeIds)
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

        // ⭐ اصلاح شد: استفاده از _repository به جای _repo و استفاده از CreateDto
        public override async Task<ActivityReportAttributeDto> CreateAsync(ActivityReportAttributeDto dto)
        {
            // Map from DTO
            var entity = _mapper.Map<ActivityReportAttributeEntity>(dto);

            // ⭐ استفاده از متد درست (BuildAssignmentsFromDto)
            entity.Assignments = BuildAssignmentsFromDto(dto.Assignments);

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // ⭐ فراخوانی متد ذخیره چک‌لیست‌ها
            await SaveChecklistAssignmentsAsync(entity.Id, dto.Checklists?.Select(x => x.Id).ToList());
            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        // ⭐ اضافه کردن متد SaveChecklistAssignmentsAsync که حذف شده بود
        private async Task SaveChecklistAssignmentsAsync(int attributeId, List<int>? checklistItemIds)
        {
            if (checklistItemIds == null || checklistItemIds.Count == 0) return;

            // ابتدا چک‌لیست‌های قبلی را پاک کن
            var existing = await _checklistAssignmentRepo.Query()
                .Where(x => x.ActivityReportAttributeId == attributeId)
                .ToListAsync();
            foreach (var item in existing)
                _checklistAssignmentRepo.Remove(item);

            // سپس موارد جدید را اضافه کن
            foreach (var itemId in checklistItemIds)
            {
                var assignment = new MaintenanceChecklistAssignmentEntity
                {
                    MaintenanceChecklistId = itemId,
                    ActivityReportAttributeId = attributeId,
                    IsActive = true,
                    SortOrder = 0
                };
                await _checklistAssignmentRepo.AddAsync(assignment);
            }
            await _checklistAssignmentRepo.SaveChangesAsync();
        }

        // ⭐ اصلاح شد: استفاده از متد به درستی در CreateAsync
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