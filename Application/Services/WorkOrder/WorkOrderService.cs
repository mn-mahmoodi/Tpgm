using Application.DTOs.Maintenance;
using Application.DTOs.WorkOrder;
using Application.Interfaces.Maintenance;
using Application.Interfaces.WorkOrder;
using Application.Services.Maintenance;
using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.WorkOrder
{
    public class WorkOrderService : IWorkOrderService
    {
        private static readonly string[] CompletedStatusNames =
            { "Completed", "Complete", "Closed", "Done", "Finished" };

        private readonly IRepository<WorkOrderEntity, int> _workOrderRepository;
        private readonly IRepository<MaintenancePartUsageEntity, int> _partUsageRepository;
        private readonly IRepository<MaintenancePersonnelUsageEntity, int> _personnelUsageRepository;
        private readonly IRepository<CatalogEntity, int> _catalogRepository;
        private readonly UserManager<UserEntity> _userManager;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;
        private readonly IMaintenanceActivityResultService _maintenanceResultService;
        private readonly IMapper _mapper;
        private readonly ILogger<WorkOrderService> _logger;

        public WorkOrderService(
            IRepository<WorkOrderEntity, int> workOrderRepository,
            IRepository<MaintenancePartUsageEntity, int> partUsageRepository,
            IRepository<MaintenancePersonnelUsageEntity, int> personnelUsageRepository,
            IRepository<CatalogEntity, int> catalogRepository,
            UserManager<UserEntity> userManager,
            IRepository<SystemEnumEntity, int> systemEnumRepository,
            IMaintenanceActivityResultService maintenanceResultService,
            IMapper mapper,
            ILogger<WorkOrderService> logger)
        {
            _workOrderRepository = workOrderRepository;
            _partUsageRepository = partUsageRepository;
            _personnelUsageRepository = personnelUsageRepository;
            _catalogRepository = catalogRepository;
            _userManager = userManager;
            _systemEnumRepository = systemEnumRepository;
            _maintenanceResultService = maintenanceResultService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<WorkOrderDto?> GetByIdAsync(int id)
        {
            var entity = await QueryWithIncludes().FirstOrDefaultAsync(w => w.Id == id);
            return entity == null ? null : _mapper.Map<WorkOrderDto>(entity);
        }

        public async Task<List<MaintenancePartUsageDto>> GetPartUsagesAsync(int workOrderId)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);
            var items = await _partUsageRepository.Query()
                .Include(p => p.Catalog)
                .Where(p => p.WorkOrderId == workOrderId)
                .OrderBy(p => p.Id)
                .ToListAsync();
            return items.Select(p => _mapper.Map<MaintenancePartUsageDto>(p)).ToList();
        }

        public async Task<List<MaintenancePersonnelUsageDto>> GetPersonnelUsagesAsync(int workOrderId)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);
            var items = await _personnelUsageRepository.Query()
                .Include(p => p.User)
                .Where(p => p.WorkOrderId == workOrderId)
                .OrderBy(p => p.Id)
                .ToListAsync();
            return items.Select(p => _mapper.Map<MaintenancePersonnelUsageDto>(p)).ToList();
        }

        public async Task<MaintenancePartUsageDto> AddPartToWorkOrderAsync(int workOrderId, CreateMaintenancePartUsageDto dto)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);

            var catalogExists = await _catalogRepository.AnyAsync(c => c.Id == dto.CatalogId);
            if (!catalogExists)
                throw new NotFoundException($"Catalog with id {dto.CatalogId} not found");

            var entity = _mapper.Map<MaintenancePartUsageEntity>(dto);
            entity.WorkOrderId = workOrderId;
            entity.MaintenanceActivityResultId = null;

            await _partUsageRepository.AddAsync(entity);
            await _partUsageRepository.SaveChangesAsync();

            _logger.LogInformation("Part usage {Id} added to WorkOrder {WorkOrderId} (Catalog {CatalogId})",
                entity.Id, workOrderId, dto.CatalogId);

            var created = await _partUsageRepository.Query()
                .Include(p => p.Catalog)
                .FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePartUsageDto>(created);
        }

        public async Task<MaintenancePersonnelUsageDto> AddPersonnelToWorkOrderAsync(int workOrderId, CreateMaintenancePersonnelUsageDto dto)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);

            var userExists = await _userManager.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                throw new NotFoundException($"User with id {dto.UserId} not found");

            var entity = _mapper.Map<MaintenancePersonnelUsageEntity>(dto);
            entity.WorkOrderId = workOrderId;
            entity.MaintenanceActivityResultId = null;

            await _personnelUsageRepository.AddAsync(entity);
            await _personnelUsageRepository.SaveChangesAsync();

            _logger.LogInformation("Personnel usage {Id} added to WorkOrder {WorkOrderId} (User {UserId})",
                entity.Id, workOrderId, dto.UserId);

            var created = await _personnelUsageRepository.Query()
                .Include(p => p.User)
                .FirstAsync(p => p.Id == entity.Id);
            return _mapper.Map<MaintenancePersonnelUsageDto>(created);
        }

        public async Task<WorkOrderDto> CompleteWorkOrderAsync(int workOrderId)
        {
            var entity = await _workOrderRepository.Query()
                .Include(w => w.Tasks)
                .FirstOrDefaultAsync(w => w.Id == workOrderId)
                ?? throw new NotFoundException($"WorkOrder with id {workOrderId} not found");

            entity.StatusId = await ResolveCompletedStatusIdAsync();
            entity.ActualEnd ??= DateTime.UtcNow;

            foreach (var task in entity.Tasks.Where(t => !t.ActualEnd.HasValue))
                task.ActualEnd = DateTime.UtcNow;

            _workOrderRepository.Update(entity);
            await _workOrderRepository.SaveChangesAsync();

            _logger.LogInformation("WorkOrder {Id} completed", workOrderId);

            // ایجاد خودکار نتایج نگهداری برای تسک‌های پیونددار
            foreach (var task in entity.Tasks.Where(t => t.MaintenanceActivityId != null))
            {
                try
                {
                    await _maintenanceResultService.CreateFromWorkOrderTaskAsync(task.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Failed to auto-create MaintenanceActivityResult from WorkOrderTask {Id}", task.Id);
                }
            }

            var dto = await GetByIdAsync(workOrderId)
                ?? throw new NotFoundException($"WorkOrder {workOrderId} not found after complete");
            return dto;
        }

        // ===== متدهای کمکی =====

        private IQueryable<WorkOrderEntity> QueryWithIncludes() =>
            _workOrderRepository.Query()
                .Include(w => w.Status)
                .Include(w => w.Priority)
                .Include(w => w.Asset)
                .Include(w => w.Tasks)
                .Include(w => w.PartUsages).ThenInclude(p => p.Catalog)
                .Include(w => w.PersonnelUsages).ThenInclude(p => p.User);

        private async Task EnsureWorkOrderExistsAsync(int workOrderId)
        {
            var exists = await _workOrderRepository.AnyAsync(w => w.Id == workOrderId);
            if (!exists)
                throw new NotFoundException($"WorkOrder with id {workOrderId} not found");
        }

        private async Task<int> ResolveCompletedStatusIdAsync()
        {
            var candidates = await _systemEnumRepository.Query()
                .Where(c => c.Parent != null && c.Parent.Name == SystemEnumTypes.WorkOrderStatus)
                .ToListAsync();

            var completed = candidates
                .Where(c => CompletedStatusNames.Contains(c.Name))
                .OrderBy(c => Array.IndexOf(CompletedStatusNames, c.Name))
                .FirstOrDefault();

            if (completed == null)
                throw new InvalidOperationException(
                    $"WorkOrderStatus 'Completed' value not found (tried: {string.Join(", ", CompletedStatusNames)})");

            return completed.Id;
        }
    }
}
