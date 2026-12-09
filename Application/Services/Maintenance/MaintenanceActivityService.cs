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
                .Include(a => a.Assignments).ThenInclude(x => x.CatalogCategory)
                .Include(a => a.Assignments).ThenInclude(x => x.Catalog)
                .Include(a => a.Assignments).ThenInclude(x => x.Asset)
                .Where(a => !a.IsDeleted);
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
            var assignmentsToRemove = await _assignmentRepository.Query()
                .Where(a => a.CatalogId == catalogId && !a.IsDeleted && !keepIds.Contains(a.MaintenanceActivityId))
                .ToListAsync();

            foreach (var assignment in assignmentsToRemove)
                _assignmentRepository.Remove(assignment);
            await _assignmentRepository.SaveChangesAsync();

            var affectedActivityIds = assignmentsToRemove.Select(a => a.MaintenanceActivityId).Distinct().ToList();
            foreach (var activityId in affectedActivityIds)
            {
                var hasOtherAssignments = await _assignmentRepository.Query()
                    .AnyAsync(a => a.MaintenanceActivityId == activityId && !a.IsDeleted);
                if (!hasOtherAssignments)
                {
                    var activity = await _activityRepository.GetByIdAsync(activityId);
                    if (activity != null) _activityRepository.Remove(activity);
                }
            }
            await _activityRepository.SaveChangesAsync();
        }

        public override async Task<MaintenanceActivityDto> CreateAsync(MaintenanceActivityDto dto)
        {
            var incoming = dto.Assignments ?? new List<MaintenanceActivityAssignmentDto>();
            ValidateAssignments(incoming);

            var entity = _mapper.Map<MaintenanceActivityEntity>(dto);

            foreach (var a in incoming)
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
            var incoming = dto.Assignments ?? new List<MaintenanceActivityAssignmentDto>();
            ValidateAssignments(incoming);

            var entity = await _activityRepository.Query()
                .Include(a => a.Assignments)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);

            // ─── Upsert به‌جای Clear (FKهای Restrict را نمی‌شکند) ───
            var incomingIds = incoming.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();

            // soft-delete برای حذف‌شده‌ها
            foreach (var old in entity.Assignments.Where(a => !a.IsDeleted && !incomingIds.Contains(a.Id)).ToList())
                old.IsDeleted = true;

            // add/update
            foreach (var inDto in incoming)
            {
                var target = inDto.Id == 0
                    ? null
                    : entity.Assignments.FirstOrDefault(a => a.Id == inDto.Id && !a.IsDeleted);

                if (target == null)
                {
                    var newAssignment = _mapper.Map<MaintenanceActivityAssignmentEntity>(inDto);
                    entity.Assignments.Add(newAssignment);
                }
                else
                {
                    _mapper.Map(inDto, target);
                }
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
                if (a.AssetId.HasValue) count++;
                if (a.CatalogId.HasValue) count++;
                if (a.CatalogCategoryId.HasValue) count++;
                if (count != 1)
                    throw new BadRequestException(
                        "هر انتساب باید دقیقاً به یکی از موارد زیر متصل باشد: برنامه سرویس، کاتالوگ‌کاتگوری، کاتالوگ یا دارایی.");
            }
        }
    }
}