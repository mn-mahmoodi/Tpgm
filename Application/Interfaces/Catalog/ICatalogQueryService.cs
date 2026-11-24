// Application/Interfaces/Warehouse/ICatalogQueryService.cs
using Application.DTOs.Catalog;
using Application.DTOs.Common;
using Core.Entities;
using Core.Enums;
using Core.Specifications;

namespace Application.Interfaces.Catalog
{
    public interface ICatalogQueryService
    {
        Task<CatalogDto?> GetByIdAsync(int id);
        Task<CatalogDto?> GetByCodeAsync(string code);
        Task<PagedResult<CatalogListDto>> QueryAsync(QueryParameters parameters);
        Task<PagedResult<CatalogListDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
        Task<IEnumerable<CatalogListDto>> GetAllAsync();
        Task<IEnumerable<CatalogListDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<CatalogListDto>> GetByEntryTypeAsync(CatalogType type);
        Task<IEnumerable<CatalogListDto>> GetActiveItemsAsync();
        Task<IEnumerable<CatalogListDto>> GetLowStockItemsAsync();

        /// <summary>جستجوی سبک برای picker/autocomplete — بدون metadata.</summary>
        Task<PagedResult<CatalogLookupDto>> LookupAsync(CatalogLookupQuery query, CancellationToken ct = default);

        /// <summary>دریافت یک آیتم سبک با Id — برای نمایش انتخاب فعلی در picker.</summary>
        Task<CatalogLookupDto?> GetLookupByIdAsync(int id, CancellationToken ct = default);
    }
}