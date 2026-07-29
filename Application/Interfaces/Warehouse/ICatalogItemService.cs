using Application.DTOs.Catalog;
using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface ICatalogItemService : IService<CatalogEntity, LibraryCatalogDto, int>
    {
        Task<LibraryCatalogDto?> GetByCodeAsync(string code);
        Task<IEnumerable<LibraryCatalogDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<LibraryCatalogDto>> GetActiveItemsAsync();
        Task<IEnumerable<LibraryCatalogDto>> GetLowStockItemsAsync();
        Task<PagedResult<LibraryCatalogDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
    }
}

