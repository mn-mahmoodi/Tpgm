using Application.DTOs.Asset;
using Core.Specifications;

namespace Application.Interfaces.Asset
{
    public interface IAssetQueryService
    {
        Task<AssetDto?> GetByIdAsync(int id);
        Task<IEnumerable<AssetListDto>> GetAllAsync();
        Task<PagedResult<AssetListDto>> QueryAsync(QueryParameters parameters);
        Task<List<AssetLocationHistoryDto>> GetLocationHistoryAsync(int assetId);
    }
}