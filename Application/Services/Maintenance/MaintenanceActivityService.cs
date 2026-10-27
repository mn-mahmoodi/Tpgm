using Application.DTOs.Maintenance;
using Application.Interfaces.Maintenance;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Maintenance
{
    public class MaintenanceActivityService
        : BaseService<MaintenanceActivityEntity, MaintenanceActivityDto, MaintenanceActivityDto, int>,
          IMaintenanceActivityService
    {
        private readonly IRepository<MaintenanceActivityEntity, int> _activityRepository;
        private readonly IRepository<MaintenanceActivityAssignmentEntity, int> _assignmentRepository;

        public MaintenanceActivityService(
            IRepository<MaintenanceActivityEntity, int> repository,
            IRepository<MaintenanceActivityAssignmentEntity, int> assignmentRepository,
            IMapper mapper,
            ILogger<MaintenanceActivityService> logger)
            : base(repository, mapper, logger)
        {
            _activityRepository = repository;
            _assignmentRepository = assignmentRepository;
        }

        private IQueryable<MaintenanceActivityEntity> BuildQuery()
        {
            return _activityRepository.Query()
                .Include(a => a.ActivityType).Include(a => a.TaskType)
                .Include(a => a.TriggerType).Include(a => a.Criticality)
                .Include(a => a.RiskLevel).Include(a => a.SourceActivity)
                //.Include(a => a.Assignments).ThenInclude(x => x.MaintenanceSchedule)
                //.Include(a => a.Assignments).ThenInclude(x => x.CatalogCategory)
                //.Include(a => a.Assignments).ThenInclude(x => x.Catalog)
                //.Include(a => a.Assignments).ThenInclude(x => x.Asset)
                .Include(a => a.Assignments)
                .Where(a => !a.IsDeleted);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByScheduleAsync(int scheduleId)
        {
            var entities = await BuildQuery()
                .Where(a => a.Assignments.Any(x => x.MaintenanceScheduleId == scheduleId && x.IsActive && !x.IsDeleted))
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogCategoryAsync(int categoryId)
        {
            var entities = await BuildQuery()
                .Where(a => a.Assignments.Any(x => x.CatalogCategoryId == categoryId && x.IsActive && !x.IsDeleted))
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByCatalogAsync(int catalogId)
        {
            var entities = await BuildQuery()
                .Where(a => a.Assignments.Any(x => x.CatalogId == catalogId && x.IsActive && !x.IsDeleted))
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task<IEnumerable<MaintenanceActivityDto>> GetByAssetAsync(int assetId)
        {
            var entities = await BuildQuery()
                .Where(a => a.Assignments.Any(x => x.AssetId == assetId && x.IsActive && !x.IsDeleted))
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            return _mapper.Map<IEnumerable<MaintenanceActivityDto>>(entities);
        }

        public async Task BulkCreateAsync(int ownerId, string ownerType, List<MaintenanceActivityDto> activities)
        {
            var entities = new List<MaintenanceActivityEntity>();
            int sort = 0;

            foreach (var dto in activities)
            {
                var entity = _mapper.Map<MaintenanceActivityEntity>(dto);
                entity.SortOrder = sort++;

                var assignment = new MaintenanceActivityAssignmentEntity
                {
                    SortOrder = entity.SortOrder,
                    IsActive = true
                };
                switch (ownerType.ToLower())
                {
                    case "schedule":
                        assignment.MaintenanceScheduleId = ownerId;
                        break;
                    case "catalogcategory":
                        assignment.CatalogCategoryId = ownerId;
                        break;
                    case "catalog":
                        assignment.CatalogId = ownerId;
                        break;
                    case "asset":
                        assignment.AssetId = ownerId;
                        break;
                }
                entity.Assignments.Add(assignment);

                entities.Add(entity);
            }

            await _activityRepository.AddRangeAsync(entities);
            await _activityRepository.SaveChangesAsync();
        }

        public async Task BulkDeleteByCatalogAsync(int catalogId, List<int> keepIds)
        {
            // حذف انتساب‌های این کاتالوگ برای فعالیت‌هایی که در keepIds نیستند
            var assignmentsToRemove = await _assignmentRepository.Query()
                .Where(a => a.CatalogId == catalogId && !a.IsDeleted && !keepIds.Contains(a.MaintenanceActivityId))
                .ToListAsync();

            foreach (var assignment in assignmentsToRemove)
            {
                _assignmentRepository.Remove(assignment);
            }
            await _assignmentRepository.SaveChangesAsync();

            // حذف فعالیت‌هایی که دیگر هیچ انتساب فعالی ندارند
            var affectedActivityIds = assignmentsToRemove.Select(a => a.MaintenanceActivityId).Distinct().ToList();
            foreach (var activityId in affectedActivityIds)
            {
                var hasOtherAssignments = await _assignmentRepository.Query()
                    .AnyAsync(a => a.MaintenanceActivityId == activityId && !a.IsDeleted);
                if (!hasOtherAssignments)
                {
                    var activity = await _activityRepository.GetByIdAsync(activityId);
                    if (activity != null)
                    {
                        _activityRepository.Remove(activity);
                    }
                }
            }
            await _activityRepository.SaveChangesAsync();
        }

        public override async Task<MaintenanceActivityDto> CreateAsync(MaintenanceActivityDto dto)
        {
            ValidateAssignments(dto.Assignments);

            var entity = _mapper.Map<MaintenanceActivityEntity>(dto);

            foreach (var a in dto.Assignments)
            {
                var assignment = _mapper.Map<MaintenanceActivityAssignmentEntity>(a);
                entity.Assignments.Add(assignment);
            }

            await _activityRepository.AddAsync(entity);
            await _activityRepository.SaveChangesAsync();

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public override async Task UpdateAsync(int id, MaintenanceActivityDto dto)
        {
            ValidateAssignments(dto.Assignments);

            var entity = await _activityRepository.Query()
                .Include(a => a.Assignments)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);

            // Replace all assignments
            entity.Assignments.Clear();
            foreach (var a in dto.Assignments)
            {
                var assignment = _mapper.Map<MaintenanceActivityAssignmentEntity>(a);
                entity.Assignments.Add(assignment);
            }

            _activityRepository.Update(entity);
            await _activityRepository.SaveChangesAsync();
        }

        private static void ValidateAssignments(List<MaintenanceActivityAssignmentDto>? assignments)
        {
            if (assignments == null) return;
            foreach (var a in assignments)
            {
                int count = 0;
                if (a.MaintenanceScheduleId.HasValue) count++;
                if (a.CatalogCategoryId.HasValue) count++;
                if (a.CatalogId.HasValue) count++;
                if (a.AssetId.HasValue) count++;
                if (count != 1)
                    throw new BadRequestException(
                        "هر انتساب باید دقیقاً به یکی از موارد زیر متصل باشد: برنامه سرویس، کاتالوگ‌کاتگوری، کاتالوگ یا دارایی.");
            }
        }
    }
}
