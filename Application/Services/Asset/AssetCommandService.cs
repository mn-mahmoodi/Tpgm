using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using Application.Interfaces.Common;
using Application.Services;
using AutoMapper;
using Core.Entities;
using Core.Entities.Asset;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
{
    public class AssetCommandService : BaseWriteService<AssetEntity, AssetDto, AssetDto, AssetDto, int>, IAssetCommandService
    {
        private readonly IRepository<AssetLocationHistoryEntity, int> _historyRepo;
        private readonly ICurrentUserService _currentUser;

        public AssetCommandService(
            IRepository<AssetEntity, int> repo,
            IRepository<AssetLocationHistoryEntity, int> historyRepo,
            ICurrentUserService currentUser,
            IMapper mapper,
            ILogger<AssetCommandService> logger)
            : base(repo, mapper, logger)
        {
            _historyRepo = historyRepo;
            _currentUser = currentUser;
        }

        public override async Task<AssetDto> CreateAsync(AssetDto dto)
        {
            var entity = _mapper.Map<AssetEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            // ⭐ ایجاد رکورد تاریخچه اولیه
            await CreateInitialHistoryAsync(entity);

            return _mapper.Map<AssetDto>(entity);
        }

        public override async Task UpdateAsync(int id, AssetDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException("Asset not found");

            // ⭐ ذخیره مقادیر قبلی برای مقایسه
            var oldLocationId = entity.LocationId;
            var oldCode = entity.LocationBasedCode;
            var oldHolderId = entity.CurrentHolderId;

            _mapper.Map(dto, entity);
            await _repository.SaveChangesAsync();

            // ⭐ اگر یکی از سه فیلد تغییر کرده باشد، تاریخچه جدید ثبت شود
            if (oldLocationId != entity.LocationId ||
                oldCode != entity.LocationBasedCode ||
                oldHolderId != entity.CurrentHolderId)
            {
                await RecordHistoryChangeAsync(entity);
            }
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) throw new NotFoundException("Asset not found");

            // ⭐ بستن رکورد جاری تاریخچه قبل از حذف
            var currentRecord = await _historyRepo.Query()
                .Where(h => h.AssetId == id && h.ToDate == null)
                .FirstOrDefaultAsync();
            if (currentRecord != null)
            {
                currentRecord.ToDate = DateTime.UtcNow;
                _historyRepo.Update(currentRecord);
            }

            await base.DeleteAsync(id);
        }

        // ⭐ متد کمکی: ایجاد رکورد تاریخچه اولیه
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
            await _historyRepo.SaveChangesAsync();
        }

        // ⭐ متد کمکی: ثبت تغییرات و بستن رکورد قبلی
        private async Task RecordHistoryChangeAsync(AssetEntity asset)
        {
            var now = DateTime.UtcNow;

            // ۱. بستن رکورد جاری
            var currentRecord = await _historyRepo.Query()
                .Where(h => h.AssetId == asset.Id && h.ToDate == null)
                .FirstOrDefaultAsync();

            if (currentRecord != null)
            {
                currentRecord.ToDate = now;
                _historyRepo.Update(currentRecord);
            }

            // ۲. درج رکورد جدید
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
            await _historyRepo.SaveChangesAsync();
        }
    }
}