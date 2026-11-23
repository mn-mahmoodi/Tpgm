// Application/Interfaces/Warehouse/ICatalogCommandService.cs
using Application.DTOs.Catalog;
using Core.Entities;

namespace Application.Interfaces.Catalog
{
    public interface ICatalogCommandService
    {
        Task<CatalogDto> CreateAsync(CatalogCreateDto dto);
        Task UpdateAsync(int id, CatalogUpdateDto dto);
        Task DeleteAsync(int id);
        Task SetVisibilityAsync(int id, VisibilityLevel visibility);
        Task ToggleActiveAsync(int id, bool isActive);
    }
}