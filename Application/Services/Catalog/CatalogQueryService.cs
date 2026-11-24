// Application/Services/Warehouse/CatalogQueryService.cs
using Application.DTOs.Catalog;
using Application.DTOs.Common;
using Application.Interfaces.Catalog;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Catalog
{
    public class CatalogQueryService : BaseReadService<CatalogEntity, CatalogListDto, CatalogDto, int>, ICatalogQueryService
    {
        private readonly IAttachmentRepository _attachmentRepository;
        private readonly IRepository<StockDocumentItemEntity, int> _stockDocumentItemRepository;

        public CatalogQueryService(
            IRepository<CatalogEntity, int> repository,
            IAttachmentRepository attachmentRepository,
            IRepository<StockDocumentItemEntity, int> stockDocumentItemRepository,
            IMapper mapper,
            ILogger<CatalogQueryService> logger)
            : base(repository, mapper, logger)
        {
            _attachmentRepository = attachmentRepository;
            _stockDocumentItemRepository = stockDocumentItemRepository;
        }

        public override async Task<CatalogDto?> GetByIdAsync(int id)
        {
            var item = await _repository.Query()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.OwnerOrgUnit)
                .Include(i => i.PrimaryWarehouse)
                .Include(i => i.AttributeValues)
                    .ThenInclude(av => av.Attribute)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null) return null;

            var dto = _mapper.Map<CatalogDto>(item);
            dto.PrimaryImageUrl = await GetPrimaryImageUrlAsync(item.Id);

            // بارگذاری موجودی اولیه از سند افتتاحیه (DocumentType = OpeningBalance)
            var openingBalance = await _stockDocumentItemRepository.Query()
                .AsNoTracking()
                .Include(i => i.StockDocument)
                .Where(i => i.CatalogId == id &&
                            i.StockDocument.Type == StockDocumentType.OpeningBalance)
                .FirstOrDefaultAsync();

            if (openingBalance != null)
            {
                // در CatalogDto فیلد InitialQuantity/InitialUnitCost نگه داشته نشد؛
                // اگر نیاز UI باقی است، این دو فیلد را به CatalogDto اضافه کنید.
                _logger.LogInformation(
                    "Opening balance for catalog {Id}: Qty={Qty}, Cost={Cost}",
                    id, openingBalance.Quantity, openingBalance.UnitCost);
            }

            return dto;
        }

        public async Task<CatalogDto?> GetByCodeAsync(string code)
        {
            var item = await _repository.Query()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.OwnerOrgUnit)
                .Include(i => i.PrimaryWarehouse)
                .Include(i => i.AttributeValues)
                    .ThenInclude(av => av.Attribute)
                .FirstOrDefaultAsync(i => i.Code == code);

            if (item == null) return null;

            var dto = _mapper.Map<CatalogDto>(item);
            dto.PrimaryImageUrl = await GetPrimaryImageUrlAsync(item.Id);
            return dto;
        }

        public override async Task<IEnumerable<CatalogListDto>> GetAllAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Include(i => i.Category)
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);
            return dtos;
        }

        public override async Task<PagedResult<CatalogListDto>> QueryAsync(QueryParameters parameters)
        {
            IQueryable<CatalogEntity> query = _repository.Query()
                .AsNoTracking()
                .Include(i => i.Category);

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

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);

            return new PagedResult<CatalogListDto>
            {
                Items = dtos,
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagedResult<CatalogListDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .AsNoTracking()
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

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);

            return new PagedResult<CatalogListDto>
            {
                Items = dtos,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<CatalogListDto>> GetByCategoryAsync(int categoryId)
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.CategoryId == categoryId || i.SubCategoryId == categoryId)
                .Include(i => i.Category)
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);
            return dtos;
        }

        public async Task<IEnumerable<CatalogListDto>> GetByEntryTypeAsync(CatalogType type)
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.Type == type)
                .Include(i => i.Category)
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);
            return dtos;
        }

        public async Task<IEnumerable<CatalogListDto>> GetActiveItemsAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.IsActive && !i.IsObsolete)
                .Include(i => i.Category)
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);
            return dtos;
        }

        public async Task<IEnumerable<CatalogListDto>> GetLowStockItemsAsync()
        {
            var items = await _repository.Query()
                .AsNoTracking()
                .Where(i => i.IsActive && !i.IsObsolete)
                .Include(i => i.Category)
                .Where(i => i.InventoryBalances.Sum(sb => sb.QuantityOnHand - sb.QuantityReserved) <= (i.ReorderPoint ?? 0))
                .OrderBy(i => i.Title)
                .ToListAsync();

            var dtos = _mapper.Map<List<CatalogListDto>>(items);
            await EnrichImagesAsync(dtos, items);
            return dtos;
        }

        // ═══════════════ Helpers ═══════════════

        private async Task<string?> GetPrimaryImageUrlAsync(int catalogId)
        {
            var attachments = await _attachmentRepository.GetByReferenceIdAsync(ReferenceType.Catalogs, catalogId);
            return attachments?
                .Where(a => a.AttachmentType == AttachmentType.Image)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.SortOrder)
                .FirstOrDefault()?.FileUrl;
        }

        /// <summary>بارگذاری تصویر اصلی برای لیست (batch-friendly، بدون N+1 کامل).</summary>
        private async Task EnrichImagesAsync(List<CatalogListDto> dtos, List<CatalogEntity> entities)
        {
            if (dtos.Count == 0) return;

            var ids = entities.Select(e => e.Id).ToList();
            var attachments = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceType == ReferenceType.Catalogs
                            && ids.Contains(a.ReferenceId)
                            && a.AttachmentType == AttachmentType.Image
                            && !a.IsDeleted)
                .Select(a => new { a.ReferenceId, a.FileUrl, a.IsPrimary, a.SortOrder })
                .ToListAsync();

            var map = attachments
                .GroupBy(a => a.ReferenceId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.IsPrimary)
                          .ThenBy(x => x.SortOrder)
                          .First().FileUrl);

            foreach (var dto in dtos)
                if (map.TryGetValue(dto.Id, out var url))
                    dto.PrimaryImageUrl = url;
        }


        public async Task<PagedResult<CatalogLookupDto>> LookupAsync(CatalogLookupQuery query, CancellationToken ct = default)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

            // ⭐ projection مستقیم — SQL فقط ستون‌های لازم را SELECT می‌کند
            IQueryable<CatalogEntity> q = _repository.Query().AsNoTracking();

            if (query.OnlyActive == true)
                q = q.Where(c => c.IsActive && !c.IsObsolete);

            if (query.CategoryId.HasValue)
                q = q.Where(c => c.CategoryId == query.CategoryId.Value);

            if (query.SubCategoryId.HasValue)
                q = q.Where(c => c.SubCategoryId == query.SubCategoryId.Value);

            if (query.Type.HasValue && query.Type.Value != CatalogType.None)
            {
                var mask = query.Type.Value;
                q = q.Where(c => (c.Type & mask) != 0);
            }

            if (!string.IsNullOrWhiteSpace(query.Term))
            {
                var t = query.Term.Trim();
                q = q.Where(c => c.Code.Contains(t) || c.Title.Contains(t));
            }

            var total = await q.CountAsync(ct);

            var items = await q
                .OrderBy(c => c.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CatalogLookupDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Title = c.Title,
                    Type = c.Type,
                    CirculationMode = c.CirculationMode,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category != null ? c.Category.Name : null,
                    IsActive = c.IsActive,
                    // تصویر اصلی را جداگانه batch می‌گیریم (چون attachment جداست)
                    PrimaryImageUrl = null,
                })
                .ToListAsync(ct);

            // ⭐ تصویر اصلی را با یک کوئری batch پر می‌کنیم (بدون N+1)
            if (items.Count > 0)
            {
                var ids = items.Select(x => x.Id).ToList();
                var images = await _attachmentRepository.Query()
                    .AsNoTracking()
                    .Where(a => a.ReferenceType == ReferenceType.Catalogs
                                && ids.Contains(a.ReferenceId)
                                && a.AttachmentType == AttachmentType.Image
                                && !a.IsDeleted)
                    .Select(a => new { a.ReferenceId, a.FileUrl, a.IsPrimary, a.SortOrder })
                    .ToListAsync(ct);

                var imageMap = images
                    .GroupBy(a => a.ReferenceId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(x => x.IsPrimary)
                              .ThenBy(x => x.SortOrder)
                              .First().FileUrl);

                foreach (var item in items)
                    if (imageMap.TryGetValue(item.Id, out var url))
                        item.PrimaryImageUrl = url;
            }

            return new PagedResult<CatalogLookupDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<CatalogLookupDto?> GetLookupByIdAsync(int id, CancellationToken ct = default)
        {
            var dto = await _repository.Query()
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CatalogLookupDto
                {
                    Id = c.Id,
                    Code = c.Code,
                    Title = c.Title,
                    Type = c.Type,
                    CirculationMode = c.CirculationMode,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category != null ? c.Category.Name : null,
                    IsActive = c.IsActive,
                    PrimaryImageUrl = null,
                })
                .FirstOrDefaultAsync(ct);

            if (dto == null) return null;

            // فقط برای یک آیتم، یک کوئری سبک
            var img = await _attachmentRepository.Query()
                .AsNoTracking()
                .Where(a => a.ReferenceType == ReferenceType.Catalogs
                            && a.ReferenceId == id
                            && a.AttachmentType == AttachmentType.Image
                            && !a.IsDeleted)
                .OrderByDescending(a => a.IsPrimary)
                .ThenBy(a => a.SortOrder)
                .Select(a => a.FileUrl)
                .FirstOrDefaultAsync(ct);

            dto.PrimaryImageUrl = img;
            return dto;
        }

    }
}