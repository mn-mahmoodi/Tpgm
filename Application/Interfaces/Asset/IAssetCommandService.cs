using Application.DTOs.Asset;
using Core.Entities;

namespace Application.Interfaces.Asset
{
    public interface IAssetCommandService
    {
        Task<AssetDto> CreateAsync(AssetDto dto);
        Task UpdateAsync(int id, AssetDto dto);
        Task DeleteAsync(int id);
    }
}