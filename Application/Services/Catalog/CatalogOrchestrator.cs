// Application/Services/Warehouse/CatalogOrchestrator.cs
using Application.DTOs.Catalog;
using Application.Interfaces.Catalog;
using Application.Interfaces.Warehouse;
using Application.Services.Maintenance;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class CatalogOrchestrator : ICatalogOrchestrator
    {
        private readonly ICatalogCommandService _commandService;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IRepository<StockDocumentEntity, int> _stockDocumentRepo;
        private readonly IRepository<StockDocumentItemEntity, int> _stockItemRepo;
        private readonly IRepository<FiscalYearEntity, int> _fiscalYearRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CatalogOrchestrator> _logger;

        public CatalogOrchestrator(
            ICatalogCommandService commandService,
            IMaintenanceActivitySyncService syncService,
            IRepository<StockDocumentEntity, int> stockDocumentRepo,
            IRepository<StockDocumentItemEntity, int> stockItemRepo,
            IRepository<FiscalYearEntity, int> fiscalYearRepo,
            IUnitOfWork unitOfWork,
            ILogger<CatalogOrchestrator> logger)
        {
            _commandService = commandService;
            _syncService = syncService;
            _stockDocumentRepo = stockDocumentRepo;
            _stockItemRepo = stockItemRepo;
            _fiscalYearRepo = fiscalYearRepo;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CatalogDto> CreateWithSideEffectsAsync(CatalogCreateDto dto)
        {
            // ۱. ایجاد کاتالوگ (تراکنش داخلی CommandService)
            var result = await _commandService.CreateAsync(dto);

            // ۲. Sync فعالیت‌های نگهداری از دسته والد (best-effort، failure نباید کل عملیات را بشکند)
            try
            {
                await _syncService.SyncCategoryToCatalogAsync(result.Id);
                _logger.LogInformation("Synced category activities to catalog {Id}", result.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing category activities to catalog {Id}", result.Id);
            }

            // ۳. سند افتتاحیه (best-effort)
            if (dto.InitialQuantity is > 0 && dto.PrimaryWarehouseId.HasValue)
            {
                try
                {
                    await UpsertOpeningBalanceAsync(
                        result.Id,
                        dto.PrimaryWarehouseId.Value,
                        dto.InitialQuantity.Value,
                        dto.InitialUnitCost ?? 0);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating initial inventory for catalog {Id}", result.Id);
                }
            }

            return result;
        }

        public async Task UpdateWithSideEffectsAsync(
            int id,
            CatalogUpdateDto dto,
            decimal? initialQuantity,
            decimal? initialUnitCost,
            int? warehouseId)
        {
            // ۱. به‌روزرسانی کاتالوگ
            await _commandService.UpdateAsync(id, dto);

            // ۲. به‌روزرسانی سند افتتاحیه در صورت ارسال مقدار
            if (initialQuantity is > 0 && warehouseId.HasValue)
            {
                await UpsertOpeningBalanceAsync(id, warehouseId.Value, initialQuantity.Value, initialUnitCost ?? 0);
            }
        }

        /// <summary>
        /// ایجاد یا به‌روزرسانی سند افتتاحیه برای (سال مالی فعال + انبار).
        /// هر ترکیب سال/انبار یک سند واحد دارد و اقلام داخلش upsert می‌شوند.
        /// </summary>
        private async Task UpsertOpeningBalanceAsync(int catalogItemId, int warehouseId, decimal quantity, decimal unitCost)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var fiscalYear = await _fiscalYearRepo.Query()
                    .FirstOrDefaultAsync(fy => fy.IsActive)
                    ?? throw new BadRequestException("سال مالی فعالی یافت نشد. ابتدا یک سال مالی را فعال کنید.");

                var document = await _stockDocumentRepo.Query()
                    .FirstOrDefaultAsync(d => d.Type == StockDocumentType.OpeningBalance
                                              && d.WarehouseId == warehouseId
                                              && d.FiscalYearId == fiscalYear.Id);

                if (document == null)
                {
                    document = new StockDocumentEntity
                    {
                        Type = StockDocumentType.OpeningBalance,
                        Code = 0,
                        Date = fiscalYear.StartDate,
                        WarehouseId = warehouseId,
                        FiscalYearId = fiscalYear.Id,
                        Status = DocumentStatus.Closed,
                        IsPosted = true,
                        PostedDate = DateTime.UtcNow,
                        TotalAmount = 0,
                        Notes = $"موجودی افتتاحیه سال مالی {fiscalYear.Year}"
                    };
                    await _stockDocumentRepo.AddAsync(document);
                    await _unitOfWork.SaveChangesAsync();
                }

                var existingItem = await _stockItemRepo.Query()
                    .FirstOrDefaultAsync(i => i.StockDocumentId == document.Id
                                              && i.CatalogId == catalogItemId);

                if (existingItem != null)
                {
                    existingItem.Quantity = quantity;
                    existingItem.UnitCost = unitCost;
                    existingItem.ToWarehouseId = warehouseId;
                    _stockItemRepo.Update(existingItem);
                }
                else
                {
                    var nextLine = await _stockItemRepo.Query()
                        .Where(i => i.StockDocumentId == document.Id)
                        .MaxAsync(i => (int?)i.LineNumber) ?? 0;

                    await _stockItemRepo.AddAsync(new StockDocumentItemEntity
                    {
                        StockDocumentId = document.Id,
                        LineNumber = nextLine + 1,
                        CatalogId = catalogItemId,
                        Quantity = quantity,
                        UnitCost = unitCost,
                        ToWarehouseId = warehouseId,
                        Notes = "Opening balance"
                    });
                }

                await _unitOfWork.SaveChangesAsync();

                document.TotalAmount = await _stockItemRepo.Query()
                    .Where(i => i.StockDocumentId == document.Id)
                    .SumAsync(i => i.Quantity * i.UnitCost);

                _stockDocumentRepo.Update(document);
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Opening balance upserted for catalog {Id}: Qty={Qty}, Cost={Cost}",
                    catalogItemId, quantity, unitCost);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error upserting opening balance for catalog {Id}", catalogItemId);
                throw;
            }
        }
    }
}