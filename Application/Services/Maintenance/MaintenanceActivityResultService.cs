using AutoMapper;
using Application.DTOs.Maintenance;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Maintenance
{
    public interface IMaintenanceActivityResultService
    {
        Task<MaintenanceActivityResultDto?> GetByIdAsync(int id);
        Task<PagedResult<MaintenanceActivityResultDto>> QueryAsync(MaintenanceActivityResultQueryParams parameters);
        Task<MaintenanceActivityResultDto> CreateAsync(CreateMaintenanceActivityResultDto dto);
        Task<MaintenanceActivityResultDto> UpdateAsync(int id, CreateMaintenanceActivityResultDto dto);
        Task DeleteAsync(int id);
        Task<List<MaintenanceActivityResultDto>> GetHistoryByActivityAsync(int maintenanceActivityId);
        Task<List<MaintenanceActivityResultDto>> GetHistoryByAssetAsync(int assetId);

        // ===== پشتیبانی از WorkOrder (توسط WorkOrderService و فرانت‌اند فراخوانی می‌شود) =====
        Task<MaintenanceActivityResultEntity> CreateFromWorkOrderTaskAsync(int workOrderTaskId);

        // ===== مصرف قطعات و نیروی انسانی (توسط فرانت‌اند فراخوانی می‌شود) =====
        Task<MaintenancePartUsageDto> AddPartToResultAsync(int resultId, CreateMaintenancePartUsageDto dto);
        Task DeletePartFromResultAsync(int resultId, int partUsageId);
        Task<MaintenancePersonnelUsageDto> AddPersonnelToResultAsync(int resultId, CreateMaintenancePersonnelUsageDto dto);
        Task DeletePersonnelFromResultAsync(int resultId, int personnelUsageId);
    }

    public class MaintenanceActivityResultQueryParams : QueryParameters
    {
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }
        public int? SourceTypeId { get; set; }
        public int? ResultStatusId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class MaintenanceActivityResultService : IMaintenanceActivityResultService
    {
        private readonly IRepository<MaintenanceActivityResultEntity, int> _repo;
        private readonly IRepository<MaintenancePartUsageEntity, int> _partRepo;
        private readonly IRepository<MaintenancePersonnelUsageEntity, int> _personnelRepo;
        private readonly IRepository<MaintenanceActivityEntity, int> _activityRepository;
        private readonly IRepository<WorkOrderTaskEntity, int> _workOrderTaskRepository;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;
        private readonly IRepository<CatalogEntity, int> _catalogRepository;
        private readonly UserManager<UserEntity> _userManager;
        private readonly IMapper _mapper;

        public MaintenanceActivityResultService(
            IRepository<MaintenanceActivityResultEntity, int> repo,
            IRepository<MaintenancePartUsageEntity, int> partRepo,
            IRepository<MaintenancePersonnelUsageEntity, int> personnelRepo,
            IRepository<MaintenanceActivityEntity, int> activityRepository,
            IRepository<WorkOrderTaskEntity, int> workOrderTaskRepository,
            IRepository<SystemEnumEntity, int> systemEnumRepository,
            IRepository<CatalogEntity, int> catalogRepository,
            UserManager<UserEntity> userManager,
            IMapper mapper)
        {
            _repo = repo;
            _partRepo = partRepo;
            _personnelRepo = personnelRepo;
            _activityRepository = activityRepository;
            _workOrderTaskRepository = workOrderTaskRepository;
            _systemEnumRepository = systemEnumRepository;
            _catalogRepository = catalogRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<MaintenanceActivityResultDto?> GetByIdAsync(int id)
        {
            var entity = await _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.SourceType)
                .Include(r => r.ResultStatus)
                .Include(r => r.PerformedBy)
                .Include(r => r.VerifiedBy)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            return entity == null ? null : _mapper.Map<MaintenanceActivityResultDto>(entity);
        }

        public async Task<PagedResult<MaintenanceActivityResultDto>> QueryAsync(MaintenanceActivityResultQueryParams p)
        {
            var query = _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.SourceType)
                .Include(r => r.ResultStatus)
                .Include(r => r.PerformedBy)
                .Include(r => r.VerifiedBy)
                .AsNoTracking();

            if (p.MaintenanceActivityId.HasValue)
                query = query.Where(r => r.MaintenanceActivityId == p.MaintenanceActivityId.Value);
            if (p.AssetId.HasValue)
                query = query.Where(r => r.AssetId == p.AssetId.Value);
            if (p.SourceTypeId.HasValue)
                query = query.Where(r => r.SourceTypeId == p.SourceTypeId.Value);
            if (p.ResultStatusId.HasValue)
                query = query.Where(r => r.ResultStatusId == p.ResultStatusId.Value);
            if (p.FromDate.HasValue)
                query = query.Where(r => r.StartTime >= p.FromDate.Value);
            if (p.ToDate.HasValue)
                query = query.Where(r => r.StartTime <= p.ToDate.Value);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(r => r.StartTime)
                .Skip((p.Page - 1) * p.PageSize)
                .Take(p.PageSize)
                .ToListAsync();

            return new PagedResult<MaintenanceActivityResultDto>
            {
                Items = _mapper.Map<List<MaintenanceActivityResultDto>>(items),
                Page = p.Page,
                PageSize = p.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<MaintenanceActivityResultDto> CreateAsync(CreateMaintenanceActivityResultDto dto)
        {
            var entity = _mapper.Map<MaintenanceActivityResultEntity>(dto);

            foreach (var partDto in dto.PartUsages)
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.MaintenanceActivityResultId = entity.Id;
                part.WorkOrderId = null;
                entity.PartUsages.Add(part);
            }

            foreach (var pDto in dto.PersonnelUsages)
            {
                var personnel = _mapper.Map<MaintenancePersonnelUsageEntity>(pDto);
                personnel.MaintenanceActivityResultId = entity.Id;
                personnel.WorkOrderId = null;
                entity.PersonnelUsages.Add(personnel);
            }

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to reload");
        }

        public async Task<MaintenanceActivityResultDto> UpdateAsync(int id, CreateMaintenanceActivityResultDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);
            _repo.Update(entity);

            var oldParts = await _partRepo.Query().Where(p => p.MaintenanceActivityResultId == id).ToListAsync();
            foreach (var p in oldParts) _partRepo.Remove(p);

            var oldPersonnel = await _personnelRepo.Query().Where(p => p.MaintenanceActivityResultId == id).ToListAsync();
            foreach (var p in oldPersonnel) _personnelRepo.Remove(p);

            foreach (var partDto in dto.PartUsages)
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.MaintenanceActivityResultId = id;
                part.WorkOrderId = null;
                await _partRepo.AddAsync(part);
            }

            foreach (var pDto in dto.PersonnelUsages)
            {
                var personnel = _mapper.Map<MaintenancePersonnelUsageEntity>(pDto);
                personnel.MaintenanceActivityResultId = id;
                personnel.WorkOrderId = null;
                await _personnelRepo.AddAsync(personnel);
            }

            await _repo.SaveChangesAsync();
            return await GetByIdAsync(id) ?? throw new Exception("Failed to reload");
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();
            _repo.Remove(entity);

            await _repo.SaveChangesAsync();
        }

        public async Task<List<MaintenanceActivityResultDto>> GetHistoryByActivityAsync(int maintenanceActivityId)
        {
            var list = await _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.SourceType)
                .Include(r => r.ResultStatus)
                .Include(r => r.PerformedBy)
                .Include(r => r.VerifiedBy)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User)
                .Where(r => r.MaintenanceActivityId == maintenanceActivityId)
                .OrderByDescending(r => r.StartTime)
                .ToListAsync();
            return _mapper.Map<List<MaintenanceActivityResultDto>>(list);
        }

        public async Task<List<MaintenanceActivityResultDto>> GetHistoryByAssetAsync(int assetId)
        {
            var list = await _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.SourceType)
                .Include(r => r.ResultStatus)
                .Include(r => r.PerformedBy)
                .Include(r => r.VerifiedBy)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User)
                .Where(r => r.AssetId == assetId)
                .OrderByDescending(r => r.StartTime)
                .ToListAsync();
            return _mapper.Map<List<MaintenanceActivityResultDto>>(list);
        }

        // ===== ایجاد خودکار از تسک دستور کار =====

        public async Task<MaintenanceActivityResultEntity> CreateFromWorkOrderTaskAsync(int workOrderTaskId)
        {
            var task = await _workOrderTaskRepository.Query()
                .Include(t => t.WorkOrder)
                .FirstOrDefaultAsync(t => t.Id == workOrderTaskId)
                ?? throw new NotFoundException($"WorkOrderTask with id {workOrderTaskId} not found");

            var maintenanceActivityId = task.MaintenanceActivityId
                ?? throw new InvalidOperationException(
                    $"WorkOrder task {workOrderTaskId} has no linked MaintenanceActivity");

            var activity = await _activityRepository.Query()
                .Include(a => a.Assignments)
                .FirstOrDefaultAsync(a => a.Id == maintenanceActivityId)
                ?? throw new NotFoundException($"MaintenanceActivity with id {maintenanceActivityId} not found");

            var sourceTypeId = await ResolveEnumIdAsync(SystemEnumTypes.MaintenanceResultSourceType, 2);

            // جلوگیری از ایجاد تکراری برای همان تسک
            var existing = await _repo.Query()
                .FirstOrDefaultAsync(r => r.SourceTypeId == sourceTypeId && r.SourceId == task.Id);
            if (existing != null)
                return existing;

            var resultStatusId = task.ActualEnd.HasValue
                ? await ResolveEnumIdAsync(SystemEnumTypes.MaintenanceResultStatus, 1)     // Success
                : await ResolveEnumIdAsync(SystemEnumTypes.MaintenanceResultStatus, 4);    // Pending

            int? durationMinutes = null;
            if (task.ActualStart.HasValue && task.ActualEnd.HasValue)
                durationMinutes = (int)(task.ActualEnd.Value - task.ActualStart.Value).TotalMinutes;

            var entity = new MaintenanceActivityResultEntity
            {
                MaintenanceActivityId = maintenanceActivityId,
                AssetId = task.WorkOrder?.AssetId ?? activity.Assignments.FirstOrDefault(x => x.AssetId != null)?.AssetId,
                SourceTypeId = sourceTypeId,
                SourceId = task.Id,
                StartTime = task.ActualStart,
                EndTime = task.ActualEnd,
                DurationMinutes = durationMinutes,
                ResultStatusId = resultStatusId,
                Notes = task.CompletionNotes,
                PerformedById = task.AssignedToId
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            return entity;
        }

        // ===== مصرف قطعات و نیروی انسانی نتیجه =====

        public async Task<MaintenancePartUsageDto> AddPartToResultAsync(int resultId, CreateMaintenancePartUsageDto dto)
        {
            var resultExists = await _repo.AnyAsync(r => r.Id == resultId);
            if (!resultExists)
                throw new NotFoundException($"MaintenanceActivityResult with id {resultId} not found");

            var catalogExists = await _catalogRepository.AnyAsync(c => c.Id == dto.CatalogId);
            if (!catalogExists)
                throw new NotFoundException($"Catalog with id {dto.CatalogId} not found");

            var entity = _mapper.Map<MaintenancePartUsageEntity>(dto);
            entity.MaintenanceActivityResultId = resultId;
            entity.WorkOrderId = null;

            await _partRepo.AddAsync(entity);
            await _partRepo.SaveChangesAsync();

            var created = await _partRepo.Query()
                .Include(p => p.Catalog)
                .FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePartUsageDto>(created);
        }

        public async Task DeletePartFromResultAsync(int resultId, int partUsageId)
        {
            var entity = await _partRepo.Query()
                .FirstOrDefaultAsync(p => p.Id == partUsageId)
                ?? throw new NotFoundException($"PartUsage with id {partUsageId} not found");

            if (entity.MaintenanceActivityResultId != resultId)
                throw new NotFoundException($"PartUsage {partUsageId} does not belong to MaintenanceActivityResult {resultId}");

            await _partRepo.SoftDeleteAsync(partUsageId);
            await _partRepo.SaveChangesAsync();
        }

        public async Task<MaintenancePersonnelUsageDto> AddPersonnelToResultAsync(int resultId, CreateMaintenancePersonnelUsageDto dto)
        {
            var resultExists = await _repo.AnyAsync(r => r.Id == resultId);
            if (!resultExists)
                throw new NotFoundException($"MaintenanceActivityResult with id {resultId} not found");

            var userExists = await _userManager.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                throw new NotFoundException($"User with id {dto.UserId} not found");

            var entity = _mapper.Map<MaintenancePersonnelUsageEntity>(dto);
            entity.MaintenanceActivityResultId = resultId;
            entity.WorkOrderId = null;

            await _personnelRepo.AddAsync(entity);
            await _personnelRepo.SaveChangesAsync();

            var created = await _personnelRepo.Query()
                .Include(p => p.User)
                .FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePersonnelUsageDto>(created);
        }

        public async Task DeletePersonnelFromResultAsync(int resultId, int personnelUsageId)
        {
            var entity = await _personnelRepo.Query()
                .FirstOrDefaultAsync(p => p.Id == personnelUsageId)
                ?? throw new NotFoundException($"PersonnelUsage with id {personnelUsageId} not found");

            if (entity.MaintenanceActivityResultId != resultId)
                throw new NotFoundException($"PersonnelUsage {personnelUsageId} does not belong to MaintenanceActivityResult {resultId}");

            await _personnelRepo.SoftDeleteAsync(personnelUsageId);
            await _personnelRepo.SaveChangesAsync();
        }

        // ===== متدهای کمکی =====

        private async Task<int> ResolveEnumIdAsync(string parentName, int childCode)
        {
            var childId = await _systemEnumRepository.Query()
                .Where(c => c.Code == childCode && c.Parent != null && c.Parent.Name == parentName)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (childId == 0)
                throw new InvalidOperationException(
                    $"SystemEnum '{parentName}' child with Code={childCode} not found");

            return childId;
        }
    }
}
