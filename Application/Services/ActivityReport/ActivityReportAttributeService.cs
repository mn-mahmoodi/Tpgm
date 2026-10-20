using Application.DTOs.ActivityReport;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.ActivityReport
{
    public interface IActivityReportAttributeService
    {
        Task<List<ActivityReportAttributeDto>> GetByFilterAsync(
            int? requirementTypeId, List<int>? scopeIds, int? unitNumber,
            List<int>? reportTypeIds);
        // درخواست واحد: همه Attributeهای فعال یک نوع گزارش (همه Scopeها — بدون وابستگی به دپارتمان)
        Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId);
        Task<ActivityReportAttributeDto?> GetByIdAsync(int id);
        Task<ActivityReportAttributeDto> CreateAsync(CreateActivityReportAttributeDto dto);
        Task<ActivityReportAttributeDto> UpdateAsync(int id, CreateActivityReportAttributeDto dto);
        Task DeleteAsync(int id);
    }

    public class ActivityReportAttributeService : IActivityReportAttributeService
    {
        private readonly IRepository<ActivityReportAttributeEntity, int> _repo;
        private readonly IRepository<MaintenanceChecklistAssignmentEntity, int> _checklistAssignmentRepo;

        private readonly IMapper _mapper;

        public ActivityReportAttributeService(
            IRepository<ActivityReportAttributeEntity, int> repo,
            IRepository<MaintenanceChecklistAssignmentEntity, int> checklistAssignmentRepo,
            IMapper mapper)
        {
            _repo = repo;
            _checklistAssignmentRepo = checklistAssignmentRepo;
            _mapper = mapper;
        }

        private IQueryable<ActivityReportAttributeEntity> BuildQuery()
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
                .Include(a => a.ChecklistAssignments)
                    .ThenInclude(ca => ca.MaintenanceChecklist)
                .Where(a => !a.IsDeleted);
        }

        public async Task<List<ActivityReportAttributeDto>> GetByFilterAsync(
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
            return _mapper.Map<List<ActivityReportAttributeDto>>(list);
        }

        public async Task<List<ActivityReportAttributeDto>> GetByReportTypeAsync(int reportTypeId)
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
            return _mapper.Map<List<ActivityReportAttributeDto>>(list);
        }

        public async Task<ActivityReportAttributeDto?> GetByIdAsync(int id)
        {
            var entity = await BuildQuery()
                .FirstOrDefaultAsync(a => a.Id == id);

            return entity == null ? null : _mapper.Map<ActivityReportAttributeDto>(entity);
        }

        public async Task<ActivityReportAttributeDto> CreateAsync(CreateActivityReportAttributeDto dto)
        {
            var entity = _mapper.Map<ActivityReportAttributeEntity>(dto);

            entity.Assignments = BuildAssignments(dto.Assignments);

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            // ⭐ ذخیره چک‌لیست‌ها برای این Attribute
            await SaveChecklistAssignmentsAsync(entity.Id, dto.Checklists);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<ActivityReportAttributeDto> UpdateAsync(int id, CreateActivityReportAttributeDto dto)
        {
            var entity = await _repo.Query()
                .Include(a => a.Assignments)
                .Include(a => a.ChecklistAssignments)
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

            // ⭐ به‌روزرسانی چک‌لیست‌ها
            await UpdateChecklistAssignmentsAsync(entity.Id, dto.Checklists);

            _repo.Update(entity);
            await _repo.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to reload");
        }

        // ⭐ متد جدید: ذخیره چک‌لیست‌های یک Attribute
        private async Task SaveChecklistAssignmentsAsync(int attributeId, List<int>? checklistItemIds)
        {
            if (checklistItemIds == null || checklistItemIds.Count == 0) return;
            // ابتدا چک‌لیست‌های قبلی را پاک کن
            var existing = await _checklistAssignmentRepo.Query()
                .Where(x => x.ActivityReportAttributeId == attributeId)
                .ToListAsync();
            foreach (var item in existing)
                _checklistAssignmentRepo.Remove(item);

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

        // ⭐ متد جدید: به‌روزرسانی چک‌لیست‌های یک Attribute
        private async Task UpdateChecklistAssignmentsAsync(int attributeId, List<int>? checklistItemIds)
        {
            // ۱. حذف انتساب‌های قبلی برای این Attribute
            var existing = await _checklistAssignmentRepo.Query()
                .Where(x => x.ActivityReportAttributeId == attributeId)
                .ToListAsync();

            foreach (var item in existing)
                _checklistAssignmentRepo.Remove(item);

            // ۲. افزودن موارد جدید
            if (checklistItemIds != null && checklistItemIds.Count > 0)
            {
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
            }

            await _checklistAssignmentRepo.SaveChangesAsync();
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

        private static List<ActivityReportAttributeAssignmentEntity> BuildAssignments(
            List<CreateAttributeAssignmentDto>? assignments)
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
