using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Application.Services.Warehouse
{
    public class StockDocumentService : BaseService<StockDocumentEntity, StockDocumentDto, StockDocumentDto, int>, IStockDocumentService
    {

        private readonly IRepository<InventoryBalanceEntity, int> _balances;
        private readonly IUnitOfWork _uow;

        public StockDocumentService(
            IRepository<StockDocumentEntity, int> repository,
            IRepository<InventoryBalanceEntity, int> balances,
            IUnitOfWork uow,
            IMapper mapper,
            ILogger<StockDocumentService> logger)
            : base(repository, mapper, logger)
        { _balances = balances; _uow = uow; }


        public async Task<int> GenerateDocumentNumberAsync(StockDocumentType documentType)
    => (await _repository.QueryWithDeleted().MaxAsync(d => (int?)d.Code) ?? 0) + 1;

        public async Task<IEnumerable<StockDocumentDto>> GetPendingApprovalAsync()
        {
            var docs = await _repository.Query().AsNoTracking()
                .Where(d => d.Status == DocumentStatus.Submitted)
                .Include(d => d.Warehouse).OrderBy(d => d.Date).ToListAsync();
            return _mapper.Map<IEnumerable<StockDocumentDto>>(docs);
        }

        private async Task<StockDocumentEntity> LoadAsync(int id, bool items = false)
        {
            var q = _repository.Query();
            if (items) q = q.Include(d => d.Items);
            return await q.FirstOrDefaultAsync(d => d.Id == id)
                   ?? throw new NotFoundException($"سند انبار {id} یافت نشد");
        }

        public async Task<StockDocumentDto> SubmitAsync(int id)
        {
            var d = await LoadAsync(id, items: true);
            if (d.Status != DocumentStatus.Draft) throw new BadRequestException("فقط پیش‌نویس قابل ارسال است");
            if (d.Items.Count == 0) throw new BadRequestException("سند بدون قلم قابل ارسال نیست");
            d.Status = DocumentStatus.Submitted;
            await _repository.SaveChangesAsync();
            return _mapper.Map<StockDocumentDto>(d);
        }

        public async Task<StockDocumentDto> ApproveAsync(int id, int approvedById)
        {
            var d = await LoadAsync(id);
            if (d.Status != DocumentStatus.Submitted) throw new BadRequestException("فقط سند ارسال‌شده قابل تأیید است");
            d.Status = DocumentStatus.Approved;
            d.ApprovedById = approvedById;
            d.ApprovedDate = DateTime.UtcNow;
            await _repository.SaveChangesAsync();
            return _mapper.Map<StockDocumentDto>(d);
        }

        public async Task<StockDocumentDto> RejectAsync(int id, string reason)
        {
            var d = await LoadAsync(id);
            if (d.Status != DocumentStatus.Submitted) throw new BadRequestException("فقط سند ارسال‌شده قابل رد است");
            if (string.IsNullOrWhiteSpace(reason)) throw new BadRequestException("دلیل رد الزامی است");
            d.Status = DocumentStatus.Rejected; d.RejectionReason = reason;
            await _repository.SaveChangesAsync();
            return _mapper.Map<StockDocumentDto>(d);
        }

        public async Task<StockDocumentDto> CancelAsync(int id)
        {
            var d = await LoadAsync(id);
            if (d.IsPosted) throw new BadRequestException("سند ثبت‌شده قابل لغو نیست");
            d.Status = DocumentStatus.Cancelled;
            await _repository.SaveChangesAsync();
            return _mapper.Map<StockDocumentDto>(d);
        }

        public async Task<StockDocumentDto> PostAsync(int id)
        {
            var doc = await LoadAsync(id, items: true);
            if (doc.Status != DocumentStatus.Approved) throw new BadRequestException("فقط سند تأییدشده قابل ثبت است");

            await _uow.BeginTransactionAsync();
            try
            {
                var touched = new List<(StockDocumentItemEntity Item, InventoryBalanceEntity Bal)>();
                foreach (var item in doc.Items.Where(i => !i.IsDeleted))
                {
                    var isIssue = item.Quantity < 0;
                    var warehouseId = isIssue
                        ? item.FromWarehouseId ?? doc.WarehouseId
                        : item.ToWarehouseId ?? doc.WarehouseId;
                    var locationId = isIssue ? item.FromLocationId : item.ToLocationId;

                    var bal = await _balances.Query().FirstOrDefaultAsync(b =>
                        b.WarehouseId == warehouseId && b.CatalogId == item.CatalogId &&
                        b.LocationId == locationId && b.BatchNumber == item.BatchNumber);

                    if (bal == null)
                    {
                        if (isIssue) throw new BadRequestException($"موجودی کالا {item.CatalogId} کافی نیست");
                        bal = new InventoryBalanceEntity
                        {
                            WarehouseId = warehouseId,
                            CatalogId = item.CatalogId,
                            LocationId = locationId,
                            BatchNumber = item.BatchNumber,
                            LotNumber = item.LotNumber,
                            ExpiryDate = item.ExpiryDate,
                            ManufactureDate = item.ManufactureDate,
                            CostMethod = "Average"
                        };
                        await _balances.AddAsync(bal);
                    }

                    if (isIssue)
                    {
                        if (bal.QuantityOnHand - bal.QuantityReserved + item.Quantity < 0)
                            throw new BadRequestException($"موجودی کالا {item.CatalogId} کافی نیست");
                        bal.LastIssueDate = DateTime.UtcNow;
                    }
                    else
                    {
                        var newQty = bal.QuantityOnHand + item.Quantity;
                        bal.UnitCost = newQty == 0
                            ? item.UnitCost
                            : (bal.QuantityOnHand * bal.UnitCost + item.Quantity * item.UnitCost) / newQty;
                        bal.LastReceiptDate = DateTime.UtcNow;
                    }
                    bal.QuantityOnHand += item.Quantity;
                    touched.Add((item, bal));
                }

                await _uow.SaveChangesAsync();
                foreach (var (item, bal) in touched) item.InventoryBalanceId = bal.Id;

                doc.Status = DocumentStatus.Posted;
                doc.IsPosted = true;
                doc.PostedDate = DateTime.UtcNow;
                await _uow.CommitTransactionAsync();
            }
            catch { await _uow.RollbackTransactionAsync(); throw; }

            return _mapper.Map<StockDocumentDto>(doc);
        }

        public async Task<StockDocumentDto> CreateFromAsync(StockDocumentCreateDto dto, int processedById)
        {
            var doc = new StockDocumentEntity
            {
                Type = dto.Type,
                Date = dto.Date,
                WarehouseId = dto.WarehouseId,
                WorkOrderId = dto.WorkOrderId,
                WorkOrderTaskId = dto.WorkOrderTaskId,
                CostCenterId = dto.CostCenterId,
                Notes = dto.Notes,
                Purpose = dto.Purpose,
                ProcessedById = processedById,
                Code = await GenerateDocumentNumberAsync(dto.Type),
                Status = DocumentStatus.Draft
            };
            var line = 1;
            foreach (var i in dto.Items)
                doc.Items.Add(new StockDocumentItemEntity
                {
                    LineNumber = line++,
                    CatalogId = i.CatalogId,
                    Quantity = i.Quantity,
                    UnitCost = i.UnitCost,
                    UnitOfMeasure = i.UnitOfMeasure,
                    FromLocationId = i.FromLocationId,
                    ToLocationId = i.ToLocationId,
                    BatchNumber = i.BatchNumber,
                    LotNumber = i.LotNumber,
                    SerialNumbers = i.SerialNumbers,
                    ExpiryDate = i.ExpiryDate,
                    Notes = i.Notes
                });
            doc.TotalAmount = doc.Items.Sum(x => Math.Abs(x.Quantity) * x.UnitCost);
            await _repository.AddAsync(doc);
            await _repository.SaveChangesAsync();
            return (await GetByIdWithDetailsAsync(doc.Id))!;
        }


        public async Task<StockDocumentDto?> GetByDocumentNumberAsync(int documentNumber)
        {
            var document = await _repository.Query()
                .Include(d => d.Warehouse)
                .Include(d => d.Items)
                    .ThenInclude(i => i.Catalog)
                .Include(d => d.Items)
                    .ThenInclude(i => i.FromLocation)
                .Include(d => d.Items)
                    .ThenInclude(i => i.ToLocation)
                .FirstOrDefaultAsync(d => d.Code == documentNumber);
            
            return document != null ? _mapper.Map<StockDocumentDto>(document) : null;
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByTypeAsync(StockDocumentType documentType)
        {
            var documents = await _repository.Query()
                .Where(d => d.Type == documentType)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByWarehouseAsync(int warehouseId)
        {
            var documents = await _repository.Query()
                .Where(d => d.WarehouseId == warehouseId)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByStatusAsync(DocumentStatus status)
        {
            var documents = await _repository.Query()
                .Where(d => d.Status == status)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }


        public async Task<IEnumerable<StockDocumentItemDto>> GetItemsByCatalogItemAsync(int catalogItemId)
        {
            var items = await _repository.Query()
                .SelectMany(d => d.Items)
                .Where(i => i.CatalogId == catalogItemId && !i.IsDeleted)
                .Include(i => i.StockDocument)
                .OrderBy(i => i.StockDocument.Date)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StockDocumentItemDto>>(items);
        }

        public async Task<StockDocumentDto?> GetByIdWithDetailsAsync(int id)
        {
            var document = await _repository.Query()
                .Include(d => d.Items)
                    .ThenInclude(i => i.Catalog)
                .Include(d => d.Warehouse)
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            return document != null ? _mapper.Map<StockDocumentDto>(document) : null;
        }

        public async Task<IEnumerable<StockDocumentDto>> GetAllWithDetailsAsync()
        {
            var documents = await _repository.Query()
                .Include(d => d.Warehouse)
                .Where(d => !d.IsDeleted)
                .OrderByDescending(d => d.Date)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<PagedResult<StockDocumentDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .Where(d => d.Date >= startDate && d.Date <= endDate)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.Date);

            var totalCount = await query.CountAsync();
            var documents = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<StockDocumentDto>
            {
                Items = _mapper.Map<List<StockDocumentDto>>(documents),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}

