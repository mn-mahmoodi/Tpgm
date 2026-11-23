using Application.DTOs.Warehouse;
using Application.Interfaces.Catalog;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Catalog
{
    public class CategoryService : BaseService<CatalogCategoryEntity, CatalogCategoryDto, CatalogCategoryDto, int>, ICategoryService
    {
        public CategoryService(
            IRepository<CatalogCategoryEntity, int> repository,
            IMapper mapper,
            ILogger<CategoryService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<CatalogCategoryDto>> GetHierarchyAsync()
        {
            var rootCategories = await _repository.Query()
                .Where(c => c.ParentId == null)
                .Include(c => c.Children)
                .ThenInclude(c => c.Children)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CatalogCategoryDto>>(rootCategories);
        }

        public async Task<IEnumerable<CatalogCategoryDto>> GetRootCategoriesAsync()
        {
            var categories = await _repository.Query()
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CatalogCategoryDto>>(categories);
        }

        public async Task<IEnumerable<CatalogCategoryDto>> GetChildrenAsync(int parentId)
        {
            var categories = await _repository.Query()
                .Where(c => c.ParentId == parentId)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CatalogCategoryDto>>(categories);
        }

        public async Task<IEnumerable<CatalogCategoryDto>> GetActiveCategoriesAsync()
        {
            var categories = await _repository.Query()
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<CatalogCategoryDto>>(categories);
        }
    }
}

