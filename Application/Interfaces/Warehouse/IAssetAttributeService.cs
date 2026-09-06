using Application.DTOs.Asset;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IAssetAttributeService : IService<AssetAttributeEntity, AssetAttributeDto, AssetAttributeDto, int>
    {
        Task<IEnumerable<AssetAttributeDto>> GetByAssetAsync(int assetId);
        Task<IEnumerable<AssetAttributeDto>> GetByAttributeTypeAsync(int attributeTypeId);
    }
}