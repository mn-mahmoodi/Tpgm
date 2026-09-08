using Application.DTOs.Asset;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Specifications;

namespace Application.Interfaces.Warehouse
{
    public interface IAssetService : IService<AssetEntity, AssetDto, AssetListDto, int>
    {
        Task<AssetDto?> GetByAssetNumberAsync(string assetNumber);
        Task<AssetDto?> GetByBarcodeAsync(string barcode);
        Task<IEnumerable<AssetDto>> GetByCatalogItemAsync(int catalogItemId);
        Task<IEnumerable<AssetDto>> GetByLocationAsync(int locationId);
        Task<IEnumerable<AssetDto>> GetByStatusAsync(AssetStatus status);
        Task<IEnumerable<AssetDto>> GetAvailableAssetsAsync(int catalogItemId);
        Task<PagedResult<AssetDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
    }
}

