using Application.DTOs.Warehouse;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface IStockDocumentService : IService<StockDocumentEntity, StockDocumentDto, StockDocumentDto, int>
    {
        Task<StockDocumentDto?> GetByDocumentNumberAsync(int documentNumber);
        Task<IEnumerable<StockDocumentDto>> GetByTypeAsync(StockDocumentType documentType);
        Task<IEnumerable<StockDocumentDto>> GetByWarehouseAsync(int warehouseId);
        Task<IEnumerable<StockDocumentDto>> GetByStatusAsync(DocumentStatus status);
        Task<IEnumerable<StockDocumentDto>> GetPendingApprovalAsync();
        Task<int> GenerateDocumentNumberAsync(StockDocumentType documentType);
        Task<StockDocumentDto> CreateFromAsync(StockDocumentCreateDto dto, int processedById);

        Task<StockDocumentDto> SubmitAsync(int id);
        Task<StockDocumentDto> ApproveAsync(int id, int approvedById);
        Task<StockDocumentDto> RejectAsync(int id, string reason);
        Task<StockDocumentDto> PostAsync(int id);
        Task<StockDocumentDto> CancelAsync(int id);
        Task<PagedResult<StockDocumentDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page = 1, int pageSize = 20);
        Task<IEnumerable<StockDocumentItemDto>> GetItemsByCatalogItemAsync(int catalogItemId);
        Task<StockDocumentDto?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<StockDocumentDto>> GetAllWithDetailsAsync();
    }
}

