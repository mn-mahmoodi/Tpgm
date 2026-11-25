using Application.DTOs.Catalog;
using Application.Interfaces.Catalog;
using Application.Interfaces.Common;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{

    public class CatalogCommandService
        : BaseWriteService<CatalogEntity, CatalogCreateDto, CatalogUpdateDto, CatalogDto, int>,
          ICatalogCommandService
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<CatalogEntity, int> _catalogRepo;
        private readonly IRepository<AssetEntity, int> _assetRepo;
        private readonly IRepository<StockDocumentItemEntity, int> _stockItemRepo;

        public CatalogCommandService(
            IRepository<CatalogEntity, int> repo,
            IRepository<AssetEntity, int> assetRepo,
            IRepository<StockDocumentItemEntity, int> stockItemRepo,
            ICurrentUserService currentUser,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CatalogCommandService> logger)
            : base(repo, mapper, logger)
        {
            _catalogRepo = repo;
            _assetRepo = assetRepo;
            _stockItemRepo = stockItemRepo;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public override async Task<CatalogDto> CreateAsync(CatalogCreateDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // یکتایی Code
                var exists = await _catalogRepo.Query()
                    .AnyAsync(c => c.Code == dto.Code);
                if (exists)
                    throw new BadRequestException($"کد کاتالوگ «{dto.Code}» قبلاً ثبت شده است.");

                var entity = _mapper.Map<CatalogEntity>(dto);

                // فیلدهای سیستمی
                entity.VisibilityChangedDate = DateTime.UtcNow;
                entity.VisibilityChangedById = _currentUser.UserId;
                if (entity.OwnerOrgUnitId == 0)
                    entity.OwnerOrgUnitId = _currentUser.SelectedOrgUnitId.Value;

                await _catalogRepo.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync(); // برای گرفتن Id

                await _unitOfWork.CommitTransactionAsync();

                return _mapper.Map<CatalogDto>(entity);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating catalog");
                throw;
            }
        }

        // ✅ امضای پایه: Task UpdateAsync(TKey id, TUpdateDto dto) → TKey=int
        public override async Task UpdateAsync(int id, CatalogUpdateDto dto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _catalogRepo.Query()
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (entity == null)
                    throw new NotFoundException($"کاتالوگ با شناسه {id} یافت نشد.");

                var oldVisibility = entity.Visibility;

                // Map فقط روی فیلدهای UpdateDto (Code دست‌نخورده می‌ماند)
                _mapper.Map(dto, entity);

                if (oldVisibility != entity.Visibility)
                {
                    entity.VisibilityChangedDate = DateTime.UtcNow;
                    entity.VisibilityChangedById = _currentUser.UserId;
                }

                _catalogRepo.Update(entity);
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating catalog {Id}", id);
                throw;
            }
        }

        public override async Task DeleteAsync(int id)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = await _catalogRepo.Query()
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (entity == null)
                    throw new NotFoundException($"کاتالوگ با شناسه {id} یافت نشد.");

                // اعتبارسنجی وابستگی — با repositoryهای تزریق‌شده
                var hasAssets = await _assetRepo.Query()
                    .AnyAsync(a => a.CatalogId == id && !a.IsDeleted);
                var hasStockItems = await _stockItemRepo.Query()
                    .AnyAsync(s => s.CatalogId == id);

                if (hasAssets || hasStockItems)
                    throw new BadRequestException("کاتالوگ دارای وابستگی فعال است و قابل حذف نیست.");

                _catalogRepo.Remove(entity);
                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting catalog {Id}", id);
                throw;
            }
        }

        public async Task SetVisibilityAsync(int id, VisibilityLevel visibility)
        {
            var entity = await _catalogRepo.Query().FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new NotFoundException($"کاتالوگ با شناسه {id} یافت نشد.");

            if (entity.Visibility == visibility) return;

            entity.Visibility = visibility;
            entity.VisibilityChangedDate = DateTime.UtcNow;
            entity.VisibilityChangedById = _currentUser.UserId;

            _catalogRepo.Update(entity);
            await _catalogRepo.SaveChangesAsync();
        }

        public async Task ToggleActiveAsync(int id, bool isActive)
        {
            var entity = await _catalogRepo.Query().FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
                throw new NotFoundException($"کاتالوگ با شناسه {id} یافت نشد.");

            entity.IsActive = isActive;
            _catalogRepo.Update(entity);
            await _catalogRepo.SaveChangesAsync();
        }
    }
}