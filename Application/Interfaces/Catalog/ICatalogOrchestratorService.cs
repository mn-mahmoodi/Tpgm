// Application/Interfaces/Warehouse/ICatalogOrchestrator.cs
using Application.DTOs.Catalog;

namespace Application.Interfaces.Catalog
{
    /// <summary>
    /// هماهنگ‌کننده عملیات دامنه‌ای کاتالوگ (سند افتتاحیه، sync نگهداری).
    /// جدا از Command/Query اصلی تا کنترلر به repositoryها وابسته نشود.
    /// </summary>
    public interface ICatalogOrchestratorService
    {
        Task<CatalogDto> CreateWithSideEffectsAsync(CatalogCreateDto dto);
        Task UpdateWithSideEffectsAsync(int id, CatalogUpdateDto dto, decimal? initialQuantity, decimal? initialUnitCost, int? warehouseId);
    }
}