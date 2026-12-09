using Application.DTOs.Asset;
using Application.DTOs.Maintenance;
using Application.Interfaces.Asset;
using Application.Interfaces.Common;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Entities.Maintenance;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetCommandService : BaseWriteService<AssetEntity, AssetCreateDto, AssetUpdateDto, AssetDto, int>, IAssetCommandService
    {
        private readonly IRepository<MaintenanceActivityAssignmentEntity, int> _assignmentRepo;
        private readonly IRepository<AssetLocationHistoryEntity, int> _historyRepo;
        private readonly IRepository<AssetStatusHistoryEntity, int> _statusHistoryRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<AssetComponentEntity, int> _componentRepo;

        public AssetCommandService(
            IRepository<AssetEntity, int> repo,
            IRepository<AssetLocationHistoryEntity, int> historyRepo,
            IRepository<AssetStatusHistoryEntity, int> statusHistoryRepo,
            IRepository<MaintenanceActivityAssignmentEntity, int> assignmentRepo,
            IRepository<AssetComponentEntity, int> componentRepo,
            IMapper mapper,
            ILogger<AssetCommandService> logger,
            IUnitOfWork unitOfWork)
            : base(repo, mapper, logger)
        {
            _assignmentRepo = assignmentRepo;
            _historyRepo = historyRepo;
            _statusHistoryRepo = statusHistoryRepo;
            _unitOfWork = unitOfWork;
            _componentRepo = componentRepo;
        }

        public override async Task<AssetDto> CreateAsync(AssetCreateDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = _mapper.Map<AssetEntity>(dto);
                entity.VisibilityChangedDate = DateTime.UtcNow;
                entity.VisibilityChangedById = _currentUser.UserId;
                // OwnerOrgUnitId در AppDbContext.SaveChanges پر می‌شود

                await _repository.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                await CreateInitialHistoryAsync(entity);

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

        public override async Task UpdateAsync(int id, AssetUpdateDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _repository.Query()
                    .Include(a => a.Attributes)
                    .Include(a => a.Taggings)
                    .FirstOrDefaultAsync(a => a.Id == id)
                    ?? throw new NotFoundException("Asset not found");

                var oldLocationId = entity.LocationId;
                var oldCode = entity.LocationBasedCode;
                var oldHolderId = entity.CurrentHolderId;
                var oldStatus = entity.Status;

                _mapper.Map(dto, entity);

                if (oldLocationId != entity.LocationId ||
                    oldCode != entity.LocationBasedCode ||
                    oldHolderId != entity.CurrentHolderId)
                {
                    await RecordHistoryChangeAsync(entity);
                }

                // ⭐ اگر وضعیت تغییر کرد، history بنویس (منطق AssetStatusService)
                if (oldStatus != entity.Status)
                {
                    await RecordStatusChangeAsync(entity, oldStatus);
                }

                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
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

                // soft-delete انتساب‌ها (به‌جای hard-delete)
                var assignments = await _assignmentRepo.Query()
                    .Where(a => a.AssetId == id && !a.IsDeleted)
                    .ToListAsync();
                foreach (var a in assignments) a.IsDeleted = true;

                // soft-delete خود دارایی
                entity.IsDeleted = true;
                _repository.Update(entity);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting asset");
                throw;
            }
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
                ToDate = null
            };
            await _historyRepo.AddAsync(history);

            // تاریخچه وضعیت اولیه
            await _statusHistoryRepo.AddAsync(new AssetStatusHistoryEntity
            {
                AssetId = asset.Id,
                Status = asset.Status,
                PreviousStatus = null,
                FromDate = DateTime.UtcNow,
                ToDate = null,
                ChangeSourceType = MaintenanceSourceType.ManualEntry
            });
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

            await _historyRepo.AddAsync(new AssetLocationHistoryEntity
            {
                AssetId = asset.Id,
                LocationId = asset.LocationId,
                Code = asset.LocationBasedCode,
                HolderId = asset.CurrentHolderId,
                FromDate = now,
                ToDate = null
            });
        }

        private async Task RecordStatusChangeAsync(AssetEntity asset, AssetStatus previousStatus)
        {
            var now = DateTime.UtcNow;

            var openRows = await _statusHistoryRepo.Query()
                .Where(s => s.AssetId == asset.Id && s.ToDate == null)
                .ToListAsync();
            foreach (var open in openRows) open.ToDate = now;

            await _statusHistoryRepo.AddAsync(new AssetStatusHistoryEntity
            {
                AssetId = asset.Id,
                Status = asset.Status,
                PreviousStatus = previousStatus,
                FromDate = now,
                ToDate = null,
                ChangeSourceType = MaintenanceSourceType.ManualEntry
            });
        }
    }
}