using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Catalog
{
    public interface ICategoryService : IService<CatalogCategoryEntity, CatalogCategoryDto, CatalogCategoryDto, int>
    {
        Task<IEnumerable<CatalogCategoryDto>> GetHierarchyAsync();
        Task<IEnumerable<CatalogCategoryDto>> GetRootCategoriesAsync();
        Task<IEnumerable<CatalogCategoryDto>> GetChildrenAsync(int parentId);
        Task<IEnumerable<CatalogCategoryDto>> GetActiveCategoriesAsync();
    }
}

