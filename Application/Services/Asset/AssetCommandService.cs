using Application.DTOs.Asset;
using Application.DTOs.Maintenance;
using Application.Interfaces.Asset;
using Application.Interfaces.Common;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Entities.Maintenance;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetCommandService : BaseWriteService<AssetEntity, AssetDto, AssetDto, AssetDto, int>, IAssetCommandService
    {
        private readonly IRepository<MaintenanceActivityAssignmentEntity, int> _assignmentRepo;
        private readonly IRepository<AssetLocationHistoryEntity, int> _historyRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<AssetComponentEntity, int> _componentRepo;

        public AssetCommandService(
            IRepository<AssetEntity, int> repo,
            IRepository<AssetLocationHistoryEntity, int> historyRepo,
            IRepository<MaintenanceActivityAssignmentEntity, int> assignmentRepo,
            IRepository<AssetComponentEntity, int> componentRepo,
            ICurrentUserService currentUser,
            IMapper mapper,
            ILogger<AssetCommandService> logger,
            IUnitOfWork unitOfWork)
            : base(repo, mapper, logger)
        {
            _assignmentRepo = assignmentRepo;
            _historyRepo = historyRepo;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            _componentRepo = componentRepo;
        }

        public override async Task<AssetDto> CreateAsync(AssetDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = _mapper.Map<AssetEntity>(dto);
                await _repository.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync(); // برای گرفتن Id

                // ایجاد تاریخچه اولیه
                await CreateInitialHistoryAsync(entity);

                // ذخیره فعالیت‌های نگهداری
                await AddMaintenanceActivitiesAsync(entity.Id, dto.MaintenanceActivities);
                //قطعات
                await AddComponentsAsync(entity.Id, dto.Components);
                // ⭐ کامیت نهایی (همه تغییرات با هم)
                await _unitOfWork.CommitTransactionAsync();

                return _mapper.Map<AssetDto>(entity);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating asset");
                throw;
            }
        }

        public override async Task UpdateAsync(int id, AssetDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) throw new NotFoundException("Asset not found");

                var oldLocationId = entity.LocationId;
                var oldCode = entity.LocationBasedCode;
                var oldHolderId = entity.CurrentHolderId;

                _mapper.Map(dto, entity);

                // ⭐ حذف و درج فعالیت‌ها (بدون SaveChanges میانی)
                await UpdateMaintenanceActivitiesAsync(id, dto.MaintenanceActivities);
                //قطعات
                await UpdateComponentsAsync(id, dto.Components);
                // ⭐ تاریخچه
                if (oldLocationId != entity.LocationId ||
                    oldCode != entity.LocationBasedCode ||
                    oldHolderId != entity.CurrentHolderId)
                {
                    await RecordHistoryChangeAsync(entity);
                }

                // ⭐ کامیت نهایی
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating asset");
                throw;
            }
        }

        public override async Task DeleteAsync(int id)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) throw new NotFoundException("Asset not found");

                // بستن تاریخچه
                var currentRecord = await _historyRepo.Query()
                    .Where(h => h.AssetId == id && h.ToDate == null)
                    .FirstOrDefaultAsync();
                if (currentRecord != null)
                {
                    currentRecord.ToDate = DateTime.UtcNow;
                    _historyRepo.Update(currentRecord);
                }

                // حذف انتساب‌ها
                var assignments = await _assignmentRepo.Query()
                    .Where(a => a.AssetId == id)
                    .ToListAsync();
                _assignmentRepo.RemoveRange(assignments);

                // حذف دارایی
                _repository.Remove(entity);

                // ⭐ کامیت نهایی
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting asset");
                throw;
            }
        }

        private async Task AddComponentsAsync(int assetId, List<AssetComponentDto>? components)
        {
            if (components == null || !components.Any()) return;

            foreach (var item in components)
            {
                var newComponent = new AssetComponentEntity
                {
                    ParentAssetId = assetId,
                    ComponentType = (AssetComponentType)item.ComponentType,
                    CatalogItemId = item.CatalogItemId,
                    ChildAssetId = item.ChildAssetId,
                    Quantity = item.Quantity,
                    Notes = item.Notes
                };
                await _componentRepo.AddAsync(newComponent);
            }
        }

        private async Task UpdateComponentsAsync(int assetId, List<AssetComponentDto>? components)
        {
            if (components == null) return;

            // ۱. حذف قبلی‌ها
            var existing = await _componentRepo.Query()
                .Where(x => x.ParentAssetId == assetId)
                .ToListAsync();
            _componentRepo.RemoveRange(existing);

            // ۲. درج جدیدها
            await AddComponentsAsync(assetId, components);
        }

        // ⭐ متد کمکی: افزودن فعالیت‌ها (بدون SaveChanges)
        private async Task AddMaintenanceActivitiesAsync(int assetId, List<MaintenanceActivityAssignmentDto>? assignments)
        {
            if (assignments == null || !assignments.Any()) return;

            foreach (var item in assignments)
            {
                var newAssignment = new MaintenanceActivityAssignmentEntity
                {
                    AssetId = assetId,
                    MaintenanceActivityId = item.MaintenanceActivityId,
                    TriggerTypeId = item.TriggerTypeId,
                    IntervalValue = item.IntervalValue,
                    IntervalUnitId = item.IntervalUnitId,
                    IntervalOperatingHours = item.IntervalOperatingHours,
                    IntervalCycles = item.IntervalCycles,
                    ConditionCriteria = item.ConditionCriteria,
                    EventTypeId = item.EventTypeId,
                    SortOrder = item.SortOrder,
                    IsActive = item.IsActive,
                    IsDeleted = false,
                    CreateDate = DateTime.UtcNow,
                    CreatedBy = _currentUser.UserId
                };
                await _assignmentRepo.AddAsync(newAssignment);
            }
        }

        // ⭐ متد کمکی: به‌روزرسانی (حذف + درج)
        private async Task UpdateMaintenanceActivitiesAsync(int assetId, List<MaintenanceActivityAssignmentDto>? assignments)
        {
            if (assignments == null) return;

            // ۱. حذف قبلی‌ها
            var existing = await _assignmentRepo.Query()
                .Where(x => x.AssetId == assetId)
                .ToListAsync();
            _assignmentRepo.RemoveRange(existing);

            // ۲. درج جدیدها
            await AddMaintenanceActivitiesAsync(assetId, assignments);
        }

        private async Task CreateInitialHistoryAsync(AssetEntity asset)
        {
            var history = new AssetLocationHistoryEntity
            {
                AssetId = asset.Id,
                LocationId = asset.LocationId,
                Code = asset.LocationBasedCode,
                HolderId = asset.CurrentHolderId,
                FromDate = DateTime.UtcNow,
                ToDate = null,
                ChangedById = _currentUser.UserId
            };
            await _historyRepo.AddAsync(history);
        }

        private async Task RecordHistoryChangeAsync(AssetEntity asset)
        {
            var now = DateTime.UtcNow;

            var currentRecord = await _historyRepo.Query()
                .Where(h => h.AssetId == asset.Id && h.ToDate == null)
                .FirstOrDefaultAsync();

            if (currentRecord != null)
            {
                currentRecord.ToDate = now;
                _historyRepo.Update(currentRecord);
            }

            var newRecord = new AssetLocationHistoryEntity
            {
                AssetId = asset.Id,
                LocationId = asset.LocationId,
                Code = asset.LocationBasedCode,
                HolderId = asset.CurrentHolderId,
                FromDate = now,
                ToDate = null,
                ChangedById = _currentUser.UserId
            };
            await _historyRepo.AddAsync(newRecord);
        }
    }
}