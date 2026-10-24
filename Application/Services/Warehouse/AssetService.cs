using Application.DTOs.Asset;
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
    public class AssetService : BaseService<AssetEntity, AssetDto, AssetListDto, int>, IAssetService
    {
        public AssetService(
            IRepository<AssetEntity, int> repository,
            IMapper mapper,
            ILogger<AssetService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<AssetDto?> GetByAssetNumberAsync(string assetNumber)
        {
            var asset = await _repository.Query()
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .Include(a => a.CurrentHolder)
                    .ThenInclude(m => m!.People)
                .FirstOrDefaultAsync(a => a.AssetNumber == assetNumber);
            
            return asset != null ? _mapper.Map<AssetDto>(asset) : null;
        }

        public async Task<AssetDto?> GetByBarcodeAsync(string barcode)
        {
            var asset = await _repository.Query()
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .FirstOrDefaultAsync(a => a.Barcode == barcode);
            
            return asset != null ? _mapper.Map<AssetDto>(asset) : null;
        }

        public async Task<IEnumerable<AssetListDto>> GetByCatalogItemAsync(int catalogItemId)
        {
            var assets = await _repository.Query()
                .Where(a => a.CatalogId == catalogItemId)
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .OrderBy(a => a.AssetNumber)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetListDto>>(assets);
        }

        public async Task<IEnumerable<AssetListDto>> GetByLocationAsync(int locationId)
        {
            var assets = await _repository.Query()
                .Where(a => a.LocationId == locationId)
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .OrderBy(a => a.AssetNumber)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetListDto>>(assets);
        }

        public async Task<IEnumerable<AssetListDto>> GetByStatusAsync(AssetStatus status)
        {
            var assets = await _repository.Query()
                .Where(a => a.StatusId == (int)status)
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .OrderBy(a => a.AssetNumber)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetListDto>>(assets);
        }

        public async Task<IEnumerable<AssetListDto>> GetAvailableAssetsAsync(int catalogItemId)
        {
            var assets = await _repository.Query()
                .Where(a => a.CatalogId == catalogItemId && a.StatusId == (int)AssetStatus.Available)
                .Include(a => a.Catalog)
                .Include(a => a.Location)
                .OrderBy(a => a.AssetNumber)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AssetListDto>>(assets);
        }

        public async Task<PagedResult<AssetListDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20)
        {
            var query = _repository.Query()
                .Where(a => a.AssetNumber.Contains(searchTerm) ||
                           (a.SerialNumber != null && a.SerialNumber.Contains(searchTerm)) ||
                           (a.Barcode != null && a.Barcode.Contains(searchTerm)) ||
                           a.Catalog.Title.Contains(searchTerm) ||
                           a.Catalog.Code.Contains(searchTerm))
                .Include(a => a.Catalog)
                .Include(a => a.Location);

            var totalCount = await query.CountAsync();
            var assets = await query
                .OrderBy(a => a.AssetNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<AssetListDto>
            {
                Items = _mapper.Map<List<AssetListDto>>(assets),
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }


        public override async Task<PagedResult<AssetListDto>> QueryAsync(QueryParameters parameters)
        {
            // شروع کوئری با بارگذاری روابط (مشابه BaseService)
            var query = _repository.Query().AsNoTracking();
            query = ApplyIncludesFromDto(query, typeof(AssetListDto));

            // ⭐ اعمال جستجو (Search) بر اساس شماره دارایی، سریال یا بارکد
            if (!string.IsNullOrEmpty(parameters.Search))
            {
                var searchTerm = parameters.Search.Trim().ToLower();
                query = query.Where(a =>
                    a.AssetNumber.ToLower().Contains(searchTerm) ||
                    (a.SerialNumber != null && a.SerialNumber.ToLower().Contains(searchTerm)) ||
                    (a.Barcode != null && a.Barcode.ToLower().Contains(searchTerm)) ||
                    (a.Catalog.Title != null && a.Catalog.Title.ToLower().Contains(searchTerm))
                );
            }

            // اعمال فیلترهای استاندارد (اگر پارامتر Filter استفاده شده باشد)
            if (!string.IsNullOrEmpty(parameters.Filter))
                query = ApplyFilter(query, parameters.Filter);

            var totalCount = await query.CountAsync();

            // مرتب‌سازی پیش‌فرض
            query = query.OrderBy(a => a.AssetNumber);

            var entities = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<AssetListDto>
            {
                Items = _mapper.Map<List<AssetListDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }
    }

}

