using Application.DTOs.Catalog;
using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface ICatalogItemService : IService<CatalogEntity, CatalogDto, CatalogDto, int>
    {
        Task<CatalogDto?> GetByCodeAsync(string code);
        Task<IEnumerable<CatalogDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<CatalogDto>> GetByEntryTypeAsync(CatalogType Type);
        Task<IEnumerable<CatalogDto>> GetActiveItemsAsync();
        Task<IEnumerable<CatalogDto>> GetLowStockItemsAsync();
        Task<PagedResult<CatalogDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
    }
}

