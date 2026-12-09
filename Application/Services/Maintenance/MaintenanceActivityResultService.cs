using Application.DTOs.Maintenance;
using AutoMapper;
using Core.Entities;
using Core.Enums;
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
        Task<MaintenanceActivityResultDto> CreateAsync(MaintenanceActivityResultCreateDto dto);
        Task<MaintenanceActivityResultDto> UpdateAsync(int id, MaintenanceActivityResultCreateDto dto);
        Task DeleteAsync(int id);
        Task<List<MaintenanceActivityResultDto>> GetHistoryByActivityAsync(int maintenanceActivityId);
        Task<List<MaintenanceActivityResultDto>> GetHistoryByAssetAsync(int assetId);
        Task<MaintenanceActivityResultEntity> CreateFromWorkOrderTaskAsync(int workOrderTaskId);
        Task<MaintenancePartUsageDto> AddPartToResultAsync(int resultId, MaintenancePartUsageCreateDto dto);
        Task DeletePartFromResultAsync(int resultId, int partUsageId);
        Task<MaintenancePersonnelUsageDto> AddPersonnelToResultAsync(int resultId, MaintenancePersonnelUsageCreateDto dto);
        Task DeletePersonnelFromResultAsync(int resultId, int personnelUsageId);
    }

    public class MaintenanceActivityResultQueryParams : QueryParameters
    {
        public int? MaintenanceActivityId { get; set; }
        public int? AssetId { get; set; }
        public MaintenanceSourceType? SourceType { get; set; }
        public MaintenanceResultStatus? ResultStatus { get; set; }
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
                .Include(r => r.PerformedBy).ThenInclude(u => u.People)
                .Include(r => r.VerifiedBy).ThenInclude(u => u.People)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User).ThenInclude(u => u.People)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null) return null;

            var dto = _mapper.Map<MaintenanceActivityResultDto>(entity);
            FillPerformedByName(dto, entity);
            return dto;
        }

        public async Task<PagedResult<MaintenanceActivityResultDto>> QueryAsync(MaintenanceActivityResultQueryParams p)
        {
            var query = _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.PerformedBy).ThenInclude(u => u.People)
                .Include(r => r.VerifiedBy).ThenInclude(u => u.People)
                .AsNoTracking();

            if (p.MaintenanceActivityId.HasValue)
                query = query.Where(r => r.MaintenanceActivityId == p.MaintenanceActivityId.Value);
            if (p.AssetId.HasValue)
                query = query.Where(r => r.AssetId == p.AssetId.Value);
            if (p.SourceType.HasValue)
                query = query.Where(r => r.SourceType == p.SourceType.Value);
            if (p.ResultStatus.HasValue)
                query = query.Where(r => r.ResultStatus == p.ResultStatus.Value);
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

            var dtos = _mapper.Map<List<MaintenanceActivityResultDto>>(items);
            for (int i = 0; i < items.Count; i++)
                FillPerformedByName(dtos[i], items[i]);

            return new PagedResult<MaintenanceActivityResultDto>
            {
                Items = dtos,
                Page = p.Page,
                PageSize = p.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<MaintenanceActivityResultDto> CreateAsync(MaintenanceActivityResultCreateDto dto)
        {
            var entity = _mapper.Map<MaintenanceActivityResultEntity>(dto);

            foreach (var partDto in dto.PartUsages ?? new())
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.MaintenanceActivityResultId = entity.Id;
                part.WorkOrderId = null;
                entity.PartUsages.Add(part);
            }

            foreach (var pDto in dto.PersonnelUsages ?? new())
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

        public async Task<MaintenanceActivityResultDto> UpdateAsync(int id, MaintenanceActivityResultCreateDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException();

            _mapper.Map(dto, entity);
            _repo.Update(entity);

            var oldParts = await _partRepo.Query().Where(p => p.MaintenanceActivityResultId == id).ToListAsync();
            foreach (var p in oldParts) _partRepo.Remove(p);

            var oldPersonnel = await _personnelRepo.Query().Where(p => p.MaintenanceActivityResultId == id).ToListAsync();
            foreach (var p in oldPersonnel) _personnelRepo.Remove(p);

            foreach (var partDto in dto.PartUsages ?? new())
            {
                var part = _mapper.Map<MaintenancePartUsageEntity>(partDto);
                part.MaintenanceActivityResultId = id;
                part.WorkOrderId = null;
                await _partRepo.AddAsync(part);
            }

            foreach (var pDto in dto.PersonnelUsages ?? new())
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
                .Include(r => r.PerformedBy).ThenInclude(u => u.People)
                .Include(r => r.VerifiedBy).ThenInclude(u => u.People)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User).ThenInclude(u => u.People)
                .Where(r => r.MaintenanceActivityId == maintenanceActivityId)
                .OrderByDescending(r => r.StartTime)
                .ToListAsync();

            var dtos = _mapper.Map<List<MaintenanceActivityResultDto>>(list);
            for (int i = 0; i < list.Count; i++) FillPerformedByName(dtos[i], list[i]);
            return dtos;
        }

        public async Task<List<MaintenanceActivityResultDto>> GetHistoryByAssetAsync(int assetId)
        {
            var list = await _repo.Query()
                .Include(r => r.MaintenanceActivity)
                .Include(r => r.Asset)
                .Include(r => r.PerformedBy).ThenInclude(u => u.People)
                .Include(r => r.VerifiedBy).ThenInclude(u => u.People)
                .Include(r => r.PartUsages).ThenInclude(p => p.Catalog)
                .Include(r => r.PersonnelUsages).ThenInclude(p => p.User).ThenInclude(u => u.People)
                .Where(r => r.AssetId == assetId)
                .OrderByDescending(r => r.StartTime)
                .ToListAsync();

            var dtos = _mapper.Map<List<MaintenanceActivityResultDto>>(list);
            for (int i = 0; i < list.Count; i++) FillPerformedByName(dtos[i], list[i]);
            return dtos;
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

            // جلوگیری از ایجاد تکراری برای همان تسک
            var existing = await _repo.Query()
                .FirstOrDefaultAsync(r => r.SourceType == MaintenanceSourceType.WorkOrder && r.SourceId == task.Id);
            if (existing != null) return existing;

            var resultStatus = task.ActualEnd.HasValue
                ? MaintenanceResultStatus.Success
                : MaintenanceResultStatus.Pending;

            int? durationMinutes = null;
            if (task.ActualStart.HasValue && task.ActualEnd.HasValue)
                durationMinutes = (int)(task.ActualEnd.Value - task.ActualStart.Value).TotalMinutes;

            var entity = new MaintenanceActivityResultEntity
            {
                MaintenanceActivityId = maintenanceActivityId,
                AssetId = task.WorkOrder?.AssetId ?? activity.Assignments.FirstOrDefault(x => x.AssetId != null)?.AssetId,
                SourceType = MaintenanceSourceType.WorkOrder,
                SourceId = task.Id,
                StartTime = task.ActualStart,
                EndTime = task.ActualEnd,
                DurationMinutes = durationMinutes,
                ResultStatus = resultStatus,
                Notes = task.CompletionNotes,
                PerformedById = task.AssignedToId
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            // ⭐ برگشت‌نویسی شناسه روی تسک (طبق 6.7)
            task.MaintenanceActivityResultId = entity.Id;
            _workOrderTaskRepository.Update(task);
            await _workOrderTaskRepository.SaveChangesAsync();

            return entity;
        }

        // ===== مصرف قطعات و نیروی انسانی =====

        public async Task<MaintenancePartUsageDto> AddPartToResultAsync(int resultId, MaintenancePartUsageCreateDto dto)
        {
            var resultExists = await _repo.AnyAsync(r => r.Id == resultId);
            if (!resultExists) throw new NotFoundException($"MaintenanceActivityResult with id {resultId} not found");

            var catalogExists = await _catalogRepository.AnyAsync(c => c.Id == dto.CatalogId);
            if (!catalogExists) throw new NotFoundException($"Catalog with id {dto.CatalogId} not found");

            var entity = _mapper.Map<MaintenancePartUsageEntity>(dto);
            entity.MaintenanceActivityResultId = resultId;
            entity.WorkOrderId = null;

            await _partRepo.AddAsync(entity);
            await _partRepo.SaveChangesAsync();

            var created = await _partRepo.Query().Include(p => p.Catalog).FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePartUsageDto>(created);
        }

        public async Task DeletePartFromResultAsync(int resultId, int partUsageId)
        {
            var entity = await _partRepo.Query().FirstOrDefaultAsync(p => p.Id == partUsageId)
                ?? throw new NotFoundException($"PartUsage with id {partUsageId} not found");

            if (entity.MaintenanceActivityResultId != resultId)
                throw new NotFoundException($"PartUsage {partUsageId} does not belong to MaintenanceActivityResult {resultId}");

            await _partRepo.SoftDeleteAsync(partUsageId);
            await _partRepo.SaveChangesAsync();
        }

        public async Task<MaintenancePersonnelUsageDto> AddPersonnelToResultAsync(int resultId, MaintenancePersonnelUsageCreateDto dto)
        {
            var resultExists = await _repo.AnyAsync(r => r.Id == resultId);
            if (!resultExists) throw new NotFoundException($"MaintenanceActivityResult with id {resultId} not found");

            var userExists = await _userManager.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists) throw new NotFoundException($"User with id {dto.UserId} not found");

            var entity = _mapper.Map<MaintenancePersonnelUsageEntity>(dto);
            entity.MaintenanceActivityResultId = resultId;
            entity.WorkOrderId = null;

            await _personnelRepo.AddAsync(entity);
            await _personnelRepo.SaveChangesAsync();

            var created = await _personnelRepo.Query().Include(p => p.User).FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePersonnelUsageDto>(created);
        }

        public async Task DeletePersonnelFromResultAsync(int resultId, int personnelUsageId)
        {
            var entity = await _personnelRepo.Query().FirstOrDefaultAsync(p => p.Id == personnelUsageId)
                ?? throw new NotFoundException($"PersonnelUsage with id {personnelUsageId} not found");

            if (entity.MaintenanceActivityResultId != resultId)
                throw new NotFoundException($"PersonnelUsage {personnelUsageId} does not belong to MaintenanceActivityResult {resultId}");

            await _personnelRepo.SoftDeleteAsync(personnelUsageId);
            await _personnelRepo.SaveChangesAsync();
        }

        // ─── Helper ─────────────────────────────────────────────────
        private static void FillPerformedByName(MaintenanceActivityResultDto dto, MaintenanceActivityResultEntity entity)
        {
            if (dto == null) return;
            if (entity.PerformedBy == null) return;
            dto.PerformedByName = entity.PerformedBy.People != null
                ? $"{entity.PerformedBy.People.Name} {entity.PerformedBy.People.LastName}".Trim()
                : entity.PerformedBy.UserName;
        }
    }
}