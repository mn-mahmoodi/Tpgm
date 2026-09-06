using Application.DTOs.Catalog;
using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class CatalogItemService : BaseService<CatalogEntity, CatalogDto, CatalogDto, int>, ICatalogItemService
    {
        private readonly IAttachmentRepository _attachmentRepository;
        private readonly IRepository<StockDocumentItemEntity, int> _stockDocumentItemRepository;

        public CatalogItemService(
            IRepository<CatalogEntity, int> repository,
            IAttachmentRepository attachmentRepository,
            IRepository<StockDocumentItemEntity, int> stockDocumentItemRepository,
            IMapper mapper,
            ILogger<CatalogItemService> logger)
            : base(repository, mapper, logger)
        {
            _attachmentRepository = attachmentRepository;
            _stockDocumentItemRepository = stockDocumentItemRepository;
        }

        public override async Task<CatalogDto?> GetByIdAsync(int id)
        {
            var item = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.AttributeValues)
                    .ThenInclude(av => av.Attribute)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
                return null;

            var dto = _mapper.Map<CatalogDto>(item);

            // Load attachments via global AttachmentEntity and compute primary image URL
            var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, item.Id);
            dto.PrimaryImageUrl = attachments?
                .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.SortOrder)
                .FirstOrDefault()
                ?.FileUrl;
            
            // Load initial inventory from opening balance stock document (DocumentType = 8)
            var openingBalance = await _stockDocumentItemRepository.Query()
                .AsNoTracking()
                .Include(i => i.StockDocument)
                .Where(i => i.CatalogId == id && 
                           i.StockDocument.DocumentTypeId == (int)Core.Enums.StockDocumentType.OpeningBalance)
                .FirstOrDefaultAsync();

            if (openingBalance != null)
            {
                dto.InitialQuantity = openingBalance.Quantity;
                dto.InitialUnitCost = openingBalance.UnitCost;
                _logger.LogInformation($"Loaded initial inventory for item {id}: Qty={openingBalance.Quantity}, Cost={openingBalance.UnitCost}");
            }
            
            return dto;
        }

        public override async Task<IEnumerable<CatalogDto>> GetAllAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Include(i => i.Category)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogDto>>(items);

            // Set primary image URL for each item from global attachments
            foreach (var dto in dtos)
            {
                var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, dto.Id);
                dto.PrimaryImageUrl = attachments?
                    .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.SortOrder)
                    .FirstOrDefault()
                    ?.FileUrl;
            }

            return dtos;
        }

        public override async Task UpdateAsync(int id, CatalogDto dto)
        {
            // Get entity without tracking to avoid navigation property issues
            var existingEntity = await _repository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
                
            if (existingEntity == null)
                throw new KeyNotFoundException($"Catalog item with ID {id} not found");

            // Map DTO to entity
            var updatedEntity = _mapper.Map<CatalogEntity>(dto);
            updatedEntity.Id = id;
            
            // Ensure navigation properties are null to prevent tracking issues
            updatedEntity.Category = null!;
            updatedEntity.SubCategory = null;
            updatedEntity.AttributeValues = null!;
            updatedEntity.Attachments = null!;
            updatedEntity.Assets = null!;
            updatedEntity.InventoryBalances = null!;
            updatedEntity.BorrowingPolicies = null!;
            
            _repository.Update(updatedEntity);
            await _repository.SaveChangesAsync();
        }

        public override async Task<PagedResult<CatalogDto>> QueryAsync(QueryParameters parameters)
        {
            IQueryable<CatalogEntity> query = _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Include(i => i.Category);

            // Apply filtering if provided
            if (!string.IsNullOrEmpty(parameters.Filter))
            {
                query = query.Where(i =>
                    i.Code.Contains(parameters.Filter) ||
                    i.Title.Contains(parameters.Filter) ||
                    (i.Description != null && i.Description.Contains(parameters.Filter)));
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(i => i.Title)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogDto>>(items);

            foreach (var dto in dtos)
            {
                var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, dto.Id);
                dto.PrimaryImageUrl = attachments?
                    .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.SortOrder)
                    .FirstOrDefault()
                    ?.FileUrl;
            }

            return new PagedResult<CatalogDto>
            {
                Items = dtos,
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<CatalogDto?> GetByCodeAsync(string code)
        {
            var item = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.AttributeValues)
                    .ThenInclude(av => av.Attribute)
                .Include(i => i.Attachments)
                .FirstOrDefaultAsync(i => i.Code == code);
            
            if (item == null)
                return null;
                
            var dto = _mapper.Map<CatalogDto>(item);
            
            // Set primary image URL from attachments (AttachmentType.Image = 0)
            dto.PrimaryImageUrl = item.Attachments?
                .Where(a => a.AttachmentTypeId == (int)Core.Enums.AttachmentType.Image)
                .FirstOrDefault(img => img.IsPrimary)?.FileUrl
                ?? item.Attachments?
                    .Where(a => a.AttachmentTypeId == (int)Core.Enums.AttachmentType.Image)
                    .OrderBy(img => img.SortOrder)
                    .FirstOrDefault()?.FileUrl;
            
            return dto;
        }

        public async Task<IEnumerable<CatalogDto>> GetByCategoryAsync(int categoryId)
        {
            var items = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Where(i => i.CategoryId == categoryId || i.SubCategoryId == categoryId)
                .Include(i => i.Category)
                .OrderBy(i => i.Title)
                .ToListAsync();
            
            var dtos = _mapper.Map<List<CatalogDto>>(items);

            foreach (var dto in dtos)
            {
                var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, dto.Id);
                dto.PrimaryImageUrl = attachments?
                    .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.SortOrder)
                    .FirstOrDefault()
                    ?.FileUrl;
            }
            
            return dtos;
        }

        public async Task<IEnumerable<CatalogDto>> GetByEntryTypeAsync(int entryTypeId)
        {
            var items = await _repository.Query()
                .AsNoTracking()  
                .Where(i => i.EntryTypeId == entryTypeId)
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogDto>>(items);

            foreach (var dto in dtos)
            {
                var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, dto.Id);
                dto.PrimaryImageUrl = attachments?
                    .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.SortOrder)
                    .FirstOrDefault()
                    ?.FileUrl;
            }

            return dtos;
        }

        public async Task<IEnumerable<CatalogDto>> GetActiveItemsAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Where(i => i.IsActive && !i.IsObsolete)
                .Include(i => i.Category)
                .Include(i => i.Attachments)
                .OrderBy(i => i.Title)
                .ToListAsync();
            
            var dtos = _mapper.Map<List<CatalogDto>>(items);
            
            // Set primary image URL for each item from attachments (AttachmentType.Image = 0)
            foreach (var dto in dtos)
            {
                var item = items.FirstOrDefault(i => i.Id == dto.Id);
                dto.PrimaryImageUrl = item?.Attachments?
                    .Where(a => a.AttachmentTypeId == (int)Core.Enums.AttachmentType.Image)
                    .FirstOrDefault(img => img.IsPrimary)?.FileUrl
                    ?? item?.Attachments?
                        .Where(a => a.AttachmentTypeId == (int)Core.Enums.AttachmentType.Image)
                        .OrderBy(img => img.SortOrder)
                        .FirstOrDefault()?.FileUrl;
            }
            
            return dtos;
        }

        public async Task<IEnumerable<CatalogDto>> GetLowStockItemsAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Where(i => i.IsActive && !i.IsObsolete)
                .Include(i => i.Category)
                .Where(i => i.InventoryBalances.Sum(sb => sb.QuantityOnHand - sb.QuantityReserved) <= i.ReorderPoint)
                .OrderBy(i => i.Title)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CatalogDto>>(items);
        }

        public async Task<PagedResult<CatalogDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .AsNoTracking()  // ✅ Don't track entities for read-only operations
                .Where(i => i.Code.Contains(searchTerm) || 
                           i.Title.Contains(searchTerm) || 
                           (i.Description != null && i.Description.Contains(searchTerm)))
                .Include(i => i.Category);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(i => i.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogDto>>(items);

            foreach (var dto in dtos)
            {
                var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalog, dto.Id);
                dto.PrimaryImageUrl = attachments?
                    .Where(a => a.AttachmentTypeId == (int)AttachmentType.Image)
                    .OrderByDescending(a => a.IsPrimary)
                    .ThenBy(a => a.SortOrder)
                    .FirstOrDefault()
                    ?.FileUrl;
            }

            return new PagedResult<CatalogDto>
            {
                Items = dtos,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}

