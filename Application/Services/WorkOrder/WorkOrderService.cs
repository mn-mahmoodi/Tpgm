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
        private readonly IRepository<WorkOrderEntity, int> _workOrderRepository;
        private readonly IRepository<MaintenancePartUsageEntity, int> _partUsageRepository;
        private readonly IRepository<MaintenancePersonnelUsageEntity, int> _personnelUsageRepository;
        private readonly IRepository<CatalogEntity, int> _catalogRepository;
        private readonly UserManager<UserEntity> _userManager;
        private readonly IRepository<SystemEnumEntity, int> _systemEnumRepository;
        private readonly IMaintenanceActivityResultService _maintenanceResultService;
        private readonly IUnitOfWork _unitOfWork;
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
            IUnitOfWork unitOfWork,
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
            _unitOfWork = unitOfWork;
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

        public async Task<MaintenancePartUsageDto> AddPartToWorkOrderAsync(int workOrderId, MaintenancePartUsageCreateDto dto)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);

            var catalogExists = await _catalogRepository.AnyAsync(c => c.Id == dto.CatalogId);
            if (!catalogExists) throw new NotFoundException($"Catalog with id {dto.CatalogId} not found");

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

        public async Task<MaintenancePersonnelUsageDto> AddPersonnelToWorkOrderAsync(int workOrderId, MaintenancePersonnelUsageCreateDto dto)
        {
            await EnsureWorkOrderExistsAsync(workOrderId);

            var userExists = await _userManager.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists) throw new NotFoundException($"User with id {dto.UserId} not found");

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
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _workOrderRepository.Query()
                    .Include(w => w.Tasks)
                    .FirstOrDefaultAsync(w => w.Id == workOrderId)
                    ?? throw new NotFoundException($"WorkOrder with id {workOrderId} not found");

                var now = DateTime.UtcNow;
                entity.Status = WorkOrderStatus.Completed;
                entity.ActualEnd ??= now;

                // تکمیل تسک‌ها
                foreach (var task in entity.Tasks.Where(t =>
                    t.Status != WorkOrderTaskStatus.Completed && t.Status != WorkOrderTaskStatus.Cancelled))
                {
                    task.Status = WorkOrderTaskStatus.Completed;
                    task.ActualEnd ??= now;
                }

                _workOrderRepository.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("WorkOrder {Id} completed", workOrderId);

                // ایجاد نتایج نگهداری برای تسک‌های پیونددار (تک‌تک)
                foreach (var task in entity.Tasks.Where(t =>
                    t.MaintenanceActivityId != null && t.MaintenanceActivityResultId == null))
                {
                    try
                    {
                        var result = await _maintenanceResultService.CreateFromWorkOrderTaskAsync(task.Id);
                        task.MaintenanceActivityResultId = result.Id;
                        _logger.LogInformation("MaintenanceActivityResult {ResultId} linked to task {TaskId}",
                            result.Id, task.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to auto-create MaintenanceActivityResult from WorkOrderTask {Id}", task.Id);
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                var dto = await GetByIdAsync(workOrderId)
                    ?? throw new NotFoundException($"WorkOrder {workOrderId} not found after complete");
                return dto;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private IQueryable<WorkOrderEntity> QueryWithIncludes() =>
            _workOrderRepository.Query().AsSplitQuery()
                .Include(w => w.Asset).Include(w => w.Catalog).Include(w => w.Supervisor)
                .Include(w => w.OwnerOrgUnit).Include(w => w.SourceTickets).Include(w => w.Tasks)
                .Include(w => w.PartUsages).ThenInclude(p => p.Catalog)
                .Include(w => w.PersonnelUsages).ThenInclude(p => p.User).ThenInclude(u => u.People)
                .Include(w => w.CreatedBy);

        private async Task EnsureWorkOrderExistsAsync(int workOrderId)
        {
            var exists = await _workOrderRepository.AnyAsync(w => w.Id == workOrderId);
            if (!exists) throw new NotFoundException($"WorkOrder with id {workOrderId} not found");
        }
    }
}