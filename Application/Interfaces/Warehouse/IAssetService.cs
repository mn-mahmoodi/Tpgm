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
        Task<IEnumerable<AssetListDto>> GetByCatalogItemAsync(int catalogItemId);
        Task<IEnumerable<AssetListDto>> GetByLocationAsync(int locationId);
        Task<IEnumerable<AssetListDto>> GetByStatusAsync(AssetStatus status);
        Task<IEnumerable<AssetListDto>> GetAvailableAssetsAsync(int catalogItemId);
        Task<PagedResult<AssetListDto>> SearchAsync(string searchTerm, int page = 1, int pageSize = 20);
    }
}

