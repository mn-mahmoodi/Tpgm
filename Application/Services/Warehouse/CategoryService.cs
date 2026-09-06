using Application.DTOs.Warehouse;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class CategoryService : BaseService<CatalogCategoryEntity, WarehouseCatalogCategoryDto, WarehouseCatalogCategoryDto, int>, ICategoryService
    {
        public CategoryService(
            IRepository<CatalogCategoryEntity, int> repository,
            IMapper mapper,
            ILogger<CategoryService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<WarehouseCatalogCategoryDto>> GetHierarchyAsync()
        {
            var rootCategories = await _repository.Query()
                .Where(c => c.ParentId == null)
                .Include(c => c.Children)
                .ThenInclude(c => c.Children)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<WarehouseCatalogCategoryDto>>(rootCategories);
        }

        public async Task<IEnumerable<WarehouseCatalogCategoryDto>> GetRootCategoriesAsync()
        {
            var categories = await _repository.Query()
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<WarehouseCatalogCategoryDto>>(categories);
        }

        public async Task<IEnumerable<WarehouseCatalogCategoryDto>> GetChildrenAsync(int parentId)
        {
            var categories = await _repository.Query()
                .Where(c => c.ParentId == parentId)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<WarehouseCatalogCategoryDto>>(categories);
        }

        public async Task<IEnumerable<WarehouseCatalogCategoryDto>> GetActiveCategoriesAsync()
        {
            var categories = await _repository.Query()
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<WarehouseCatalogCategoryDto>>(categories);
        }
    }
}

