using Application.DTOs.Asset;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface IAssetTransactionService : IService<AssetTransactionEntity, AssetTransactionDto, AssetTransactionDto, int>
    {
        Task<IEnumerable<AssetTransactionDto>> GetByAssetAsync(int assetId);
        Task<IEnumerable<AssetTransactionDto>> GetByMemberAsync(int memberId);
        Task<IEnumerable<AssetTransactionDto>> GetActiveByMemberAsync(int memberId);
        Task<IEnumerable<AssetTransactionDto>> GetByStatusAsync(TransactionStatus status);
        Task<IEnumerable<AssetTransactionDto>> GetOverdueAsync();
        Task<AssetTransactionDto?> GetActiveByAssetAsync(int assetId);
        Task<AssetTransactionDto> CheckOutAsync(int assetId, int memberId, int? borrowingPolicyId = null);
        Task<AssetTransactionDto> CheckInAsync(int transactionId, string? notes = null);
        Task<AssetTransactionDto> RenewAsync(int transactionId);
        Task<PagedResult<AssetTransactionDto>> GetHistoryAsync(int assetId, int page = 1, int pageSize = 20);
    }
}

