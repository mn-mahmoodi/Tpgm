using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface ICategoryService : IService<CatalogCategoryEntity, WarehouseCatalogCategoryDto, WarehouseCatalogCategoryDto, int>
    {
        Task<IEnumerable<WarehouseCatalogCategoryDto>> GetHierarchyAsync();
        Task<IEnumerable<WarehouseCatalogCategoryDto>> GetRootCategoriesAsync();
        Task<IEnumerable<WarehouseCatalogCategoryDto>> GetChildrenAsync(int parentId);
        Task<IEnumerable<WarehouseCatalogCategoryDto>> GetActiveCategoriesAsync();
    }
}

