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
        public StockDocumentService(
            IRepository<StockDocumentEntity, int> repository,
            IMapper mapper,
            ILogger<StockDocumentService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<StockDocumentDto?> GetByDocumentNumberAsync(string documentNumber)
        {
            var document = await _repository.Query()
                .Include(d => d.Warehouse)
                .Include(d => d.Items)
                    .ThenInclude(i => i.Catalog)
                .Include(d => d.Items)
                    .ThenInclude(i => i.FromLocation)
                .Include(d => d.Items)
                    .ThenInclude(i => i.ToLocation)
                .FirstOrDefaultAsync(d => d.DocumentNumber == documentNumber);
            
            return document != null ? _mapper.Map<StockDocumentDto>(document) : null;
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByTypeAsync(StockDocumentType documentType)
        {
            var documents = await _repository.Query()
                .Where(d => d.DocumentTypeId == (int)documentType)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.DocumentDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByWarehouseAsync(int warehouseId)
        {
            var documents = await _repository.Query()
                .Where(d => d.WarehouseId == warehouseId)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.DocumentDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<IEnumerable<StockDocumentDto>> GetByStatusAsync(DocumentStatus status)
        {
            var documents = await _repository.Query()
                .Where(d => d.StatusId == (int)status)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.DocumentDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<IEnumerable<StockDocumentDto>> GetPendingApprovalAsync()
        {
            var documents = await _repository.Query()
                .Where(d => d.StatusId == (int)DocumentStatus.Submitted)
                .Include(d => d.Warehouse)
                .OrderBy(d => d.DocumentDate)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<string> GenerateDocumentNumberAsync(StockDocumentType documentType)
        {
            var prefix = documentType switch
            {
                StockDocumentType.Receipt => "GRN",
                StockDocumentType.Issue => "ISS",
                StockDocumentType.Transfer => "TRF",
                StockDocumentType.Adjustment => "ADJ",
                StockDocumentType.OpeningBalance => "OPN",
                StockDocumentType.Return => "RET",
                StockDocumentType.WriteOff => "WRT",
                StockDocumentType.Production => "PRD",
                _ => "DOC"
            };

            var year = DateTime.UtcNow.Year;
            var lastDocument = await _repository.Query()
                .Where(d => d.DocumentTypeId == (int)documentType && d.DocumentNumber.StartsWith($"{prefix}-{year}"))
                .OrderByDescending(d => d.DocumentNumber)
                .FirstOrDefaultAsync();

            var sequence = 1;
            if (lastDocument != null)
            {
                var parts = lastDocument.DocumentNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out var lastSeq))
                {
                    sequence = lastSeq + 1;
                }
            }

            return $"{prefix}-{year}-{sequence:D5}";
        }

        public async Task<StockDocumentDto> SubmitAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Stock document with ID {id} not found");

            if (document.StatusId != (int)DocumentStatus.Draft)
                throw new BadRequestException("Only draft documents can be submitted");

            document.StatusId = (int)DocumentStatus.Submitted;
            _repository.Update(document);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StockDocumentDto>(document);
        }

        public async Task<StockDocumentDto> ApproveAsync(int id, int approvedById)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Stock document with ID {id} not found");

            if (document.StatusId != (int)DocumentStatus.Submitted)
                throw new BadRequestException("Only submitted documents can be approved");

            document.StatusId = (int)DocumentStatus.Approved;
            document.ApprovedById = approvedById;
            document.ApprovedDate = DateTime.UtcNow;
            _repository.Update(document);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StockDocumentDto>(document);
        }

        public async Task<StockDocumentDto> RejectAsync(int id, string reason)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Stock document with ID {id} not found");

            if (document.StatusId != (int)DocumentStatus.Submitted)
                throw new BadRequestException("Only submitted documents can be rejected");

            document.StatusId = (int)DocumentStatus.Rejected;
            document.RejectionReason = reason;
            _repository.Update(document);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StockDocumentDto>(document);
        }

        public async Task<StockDocumentDto> PostAsync(int id)
        {
            var document = await _repository.Query()
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (document == null)
                throw new NotFoundException($"Stock document with ID {id} not found");

            if (document.StatusId != (int)DocumentStatus.Approved)
                throw new BadRequestException("Only approved documents can be posted");

            document.StatusId = (int)DocumentStatus.Posted;
            document.IsPosted = true;
            document.PostedDate = DateTime.UtcNow;
            
            // TODO: Update stock balances based on document type and items
            
            _repository.Update(document);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StockDocumentDto>(document);
        }

        public async Task<StockDocumentDto> CancelAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new NotFoundException($"Stock document with ID {id} not found");

            if (document.IsPosted)
                throw new BadRequestException("Posted documents cannot be cancelled");

            document.StatusId = (int)DocumentStatus.Cancelled;
            _repository.Update(document);
            await _repository.SaveChangesAsync();

            return _mapper.Map<StockDocumentDto>(document);
        }

        public async Task<IEnumerable<StockDocumentItemDto>> GetItemsByCatalogItemAsync(int catalogItemId)
        {
            var items = await _repository.Query()
                .SelectMany(d => d.Items)
                .Where(i => i.CatalogId == catalogItemId && !i.IsDeleted)
                .Include(i => i.StockDocument)
                .OrderBy(i => i.StockDocument.DocumentDate)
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
                .OrderByDescending(d => d.DocumentDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StockDocumentDto>>(documents);
        }

        public async Task<PagedResult<StockDocumentDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .Where(d => d.DocumentDate >= startDate && d.DocumentDate <= endDate)
                .Include(d => d.Warehouse)
                .OrderByDescending(d => d.DocumentDate);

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

