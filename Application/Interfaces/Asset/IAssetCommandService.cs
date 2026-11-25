using Application.DTOs.Asset;
using Core.Entities;

namespace Application.Interfaces.Asset
{
    public interface IAssetCommandService
    {
        Task<AssetDto> CreateAsync(AssetCreateDto dto);
        Task UpdateAsync(int id, AssetUpdateDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
    }
}