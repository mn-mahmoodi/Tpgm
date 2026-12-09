// Application/Services/Warehouse/CatalogOrchestratorService.cs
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
    public class CatalogOrchestratorService : ICatalogOrchestratorService
    {
        private readonly ICatalogCommandService _commandService;
        private readonly IMaintenanceActivitySyncService _syncService;
        private readonly IRepository<StockDocumentEntity, int> _stockDocumentRepo;
        private readonly IRepository<StockDocumentItemEntity, int> _stockItemRepo;
        private readonly IRepository<FiscalYearEntity, int> _fiscalYearRepo;
        private readonly IRepository<InventoryBalanceEntity, int> _balanceRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CatalogOrchestratorService> _logger;

        public CatalogOrchestratorService(
            ICatalogCommandService commandService,
            IMaintenanceActivitySyncService syncService,
            IRepository<StockDocumentEntity, int> stockDocumentRepo,
            IRepository<StockDocumentItemEntity, int> stockItemRepo,
            IRepository<FiscalYearEntity, int> fiscalYearRepo,
            IRepository<InventoryBalanceEntity, int> balanceRepo,
            IUnitOfWork unitOfWork,
            ILogger<CatalogOrchestratorService> logger)
        {
            _commandService = commandService;
            _syncService = syncService;
            _stockDocumentRepo = stockDocumentRepo;
            _stockItemRepo = stockItemRepo;
            _fiscalYearRepo = fiscalYearRepo;
            _balanceRepo = balanceRepo;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CatalogDto> CreateWithSideEffectsAsync(CatalogCreateDto dto)
        {
            // ۱. ایجاد کاتالوگ (تراکنش داخلی CommandService)
            var result = await _commandService.CreateAsync(dto);

            // ۲. Sync فعالیت‌های نگهداری از دسته والد (best-effort)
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
            await _commandService.UpdateAsync(id, dto);

            if (initialQuantity is > 0 && warehouseId.HasValue)
            {
                await UpsertOpeningBalanceAsync(id, warehouseId.Value, initialQuantity.Value, initialUnitCost ?? 0);
            }
        }

        /// <summary>
        /// ایجاد یا به‌روزرسانی سند افتتاحیه برای (سال مالی فعال + انبار).
        /// هر ترکیب سال/انبار یک سند واحد دارد و اقلام داخلش upsert می‌شوند.
        /// هم‌زمان موجودی انبار (InventoryBalance) با delta به‌روز می‌شود.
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
                    // تولید Code واقعی (به‌جای 0 که یونیک index را می‌شکند)
                    var nextCode = (await _stockDocumentRepo.QueryWithDeleted()
                        .MaxAsync(d => (int?)d.Code) ?? 0) + 1;

                    document = new StockDocumentEntity
                    {
                        Type = StockDocumentType.OpeningBalance,
                        Code = nextCode,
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

                var previousQuantity = existingItem?.Quantity ?? 0;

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

                // ─── به‌روزرسانی InventoryBalance با delta ─────────────────────
                var delta = quantity - previousQuantity;
                if (delta != 0)
                {
                    var balance = await _balanceRepo.Query()
                        .FirstOrDefaultAsync(b => b.WarehouseId == warehouseId
                                                  && b.CatalogId == catalogItemId
                                                  && b.LocationId == null);

                    if (balance == null)
                    {
                        balance = new InventoryBalanceEntity
                        {
                            WarehouseId = warehouseId,
                            CatalogId = catalogItemId,
                            LocationId = null,
                            QuantityOnHand = 0,
                            UnitCost = unitCost,
                            CostMethod = "Average"
                        };
                        await _balanceRepo.AddAsync(balance);
                    }

                    var newQty = balance.QuantityOnHand + delta;
                    if (newQty < 0)
                        throw new BadRequestException($"موجودی کالا {catalogItemId} کافی نیست");

                    // میانگین موزون برای delta مثبت
                    if (delta > 0 && newQty > 0)
                    {
                        balance.UnitCost = (balance.QuantityOnHand * balance.UnitCost
                                            + delta * unitCost) / newQty;
                        balance.LastReceiptDate = DateTime.UtcNow;
                    }
                    else if (delta < 0)
                    {
                        balance.LastIssueDate = DateTime.UtcNow;
                    }

                    balance.QuantityOnHand = newQty;
                    _balanceRepo.Update(balance);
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