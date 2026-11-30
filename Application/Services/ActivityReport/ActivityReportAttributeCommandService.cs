using Application.DTOs.ActivityReport;
using Application.Interfaces.ActivityReport;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.ActivityReport;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.ActivityReport
{
    public class ActivityReportAttributeCommandService : BaseWriteService<ActivityReportAttributeEntity, CreateActivityReportAttributeDto, CreateActivityReportAttributeDto, ActivityReportAttributeDto, int>, IActivityReportAttributeCommandService
    {
        private readonly IRepository<MaintenanceChecklistAssignmentEntity, int> _checklistAssignmentRepo;
        private readonly IRepository<ActivityReportAttributeAssignmentEntity, int> _assignmentRepository;
        public ActivityReportAttributeCommandService(
            IRepository<ActivityReportAttributeEntity, int> repo,
            IRepository<MaintenanceChecklistAssignmentEntity, int> checklistAssignmentRepo,
            IRepository<ActivityReportAttributeAssignmentEntity, int> assignmentRepository,
            IMapper mapper,
            ILogger<ActivityReportAttributeCommandService> logger)
            : base(repo, mapper, logger)
        {
            _checklistAssignmentRepo = checklistAssignmentRepo;
            _assignmentRepository = assignmentRepository;
        }

        public override async Task<ActivityReportAttributeDto> CreateAsync(CreateActivityReportAttributeDto dto)
        {
            var entity = _mapper.Map<ActivityReportAttributeEntity>(dto);
            entity.Assignments = BuildAssignments(dto.Assignments);

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            await SaveChecklistAssignmentsAsync(entity.Id, dto.Checklists);

            // خواندن مجدد از دیتابیس برای برگرداندن DTO کامل
            return _mapper.Map<ActivityReportAttributeDto>(await _repository.Query()
                .Include(a => a.Assignments)
                .Include(a => a.ChecklistAssignments).ThenInclude(c => c.MaintenanceChecklist)
                .FirstOrDefaultAsync(a => a.Id == entity.Id));
        }

        // ⭐️ ۱. ابتدا ریپازیتوری فرزند را در سازنده کلاس تزریق کنید:
        // private readonly IRepository<ActivityReportAttributeAssignmentEntity, int> _assignmentRepository;
        // در سازنده: this._assignmentRepository = assignmentRepository;

        public override async Task UpdateAsync(int id, CreateActivityReportAttributeDto dto)
        {
            var entity = await _repository.Query()
                .Include(a => a.Assignments)
                .Include(a => a.ChecklistAssignments)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);

            // ⭐️ ۲. به جای Clear()، ابتدا انتساب‌های قبلی را از دیتابیس حذف می‌کنیم
            if (entity.Assignments != null && entity.Assignments.Any())
            {
                var existingAssignments = entity.Assignments.ToList();

                // علامت‌گذاری برای حذف از دیتابیس
                _assignmentRepository.RemoveRange(existingAssignments);

                // پاک کردن لیست در حافظه
                entity.Assignments.Clear();
            }

            // ۳. درج انتساب‌های جدید
            foreach (var assignment in BuildAssignments(dto.Assignments))
            {
                entity.Assignments.Add(assignment);
            }

            await UpdateChecklistAssignmentsAsync(entity.Id, dto.Checklists);

            // ⭐️ ۳. اگر موجودیت از قبل Track شده است (چون از Query استفاده کردید)، 
            // نیازی به _repository.Update(entity) نیست، اما اگر در BaseRepository 
            // از AsNoTracking استفاده کرده‌اید، این خط را نگه دارید.
            _repository.Update(entity);

            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync000(int id, CreateActivityReportAttributeDto dto)
        {
            var entity = await _repository.Query()
                .Include(a => a.Assignments)
                .Include(a => a.ChecklistAssignments)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);

            // پاک کردن و درج مجدد Assignments
            entity.Assignments.Clear();
            foreach (var assignment in BuildAssignments(dto.Assignments))
                entity.Assignments.Add(assignment);

            await UpdateChecklistAssignmentsAsync(entity.Id, dto.Checklists);

            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }

        private async Task SaveChecklistAssignmentsAsync(int attributeId, List<int>? checklistItemIds)
        {
            if (checklistItemIds == null || checklistItemIds.Count == 0) return;

            var existing = await _checklistAssignmentRepo.Query()
                .Where(x => x.ActivityReportAttributeId == attributeId)
                .ToListAsync();
            foreach (var item in existing) _checklistAssignmentRepo.Remove(item);

            foreach (var itemId in checklistItemIds)
            {
                await _checklistAssignmentRepo.AddAsync(new MaintenanceChecklistAssignmentEntity
                {
                    MaintenanceChecklistId = itemId,
                    ActivityReportAttributeId = attributeId,
                    IsActive = true,
                    SortOrder = 0
                });
            }
            await _checklistAssignmentRepo.SaveChangesAsync();
        }

        private async Task UpdateChecklistAssignmentsAsync(int attributeId, List<int>? checklistItemIds)
        {
            var existing = await _checklistAssignmentRepo.Query()
                .Where(x => x.ActivityReportAttributeId == attributeId)
                .ToListAsync();
            foreach (var item in existing) _checklistAssignmentRepo.Remove(item);

            if (checklistItemIds != null)
            {
                foreach (var itemId in checklistItemIds)
                {
                    await _checklistAssignmentRepo.AddAsync(new MaintenanceChecklistAssignmentEntity
                    {
                        MaintenanceChecklistId = itemId,
                        ActivityReportAttributeId = attributeId,
                        IsActive = true,
                        SortOrder = 0
                    });
                }
            }
            await _checklistAssignmentRepo.SaveChangesAsync();
        }

        private static List<ActivityReportAttributeAssignmentEntity> BuildAssignments(List<CreateAttributeAssignmentDto>? assignments)
        {
            if (assignments == null || assignments.Count == 0) return new List<ActivityReportAttributeAssignmentEntity>();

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