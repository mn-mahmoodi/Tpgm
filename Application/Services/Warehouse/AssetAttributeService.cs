using Application.DTOs.Asset;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class AssetAttributeService : BaseService<AssetAttributeEntity, AssetAttributeDto, AssetAttributeDto, int>, IAssetAttributeService
    {
        public AssetAttributeService(
            IRepository<AssetAttributeEntity, int> repository,
            IMapper mapper,
            ILogger<AssetAttributeService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<AssetAttributeDto>> GetByAssetAsync(int assetId)
        {
            var attributes = await _repository.Query()
                .AsNoTracking()
                .Where(a => a.AssetId == assetId)
                .Include(a => a.AttributeType)
                .Include(a => a.AttributeValue)
                .Include(a => a.Asset).ThenInclude(a => a.CatalogItem)
                .OrderBy(a => a.DisplayOrder)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssetAttributeDto>>(attributes);
        }

        public async Task<IEnumerable<AssetAttributeDto>> GetByAttributeTypeAsync(int attributeTypeId)
        {
            var attributes = await _repository.Query()
                .AsNoTracking()
                .Where(a => a.AttributeTypeId == attributeTypeId)
                .Include(a => a.AttributeType)
                .Include(a => a.AttributeValue)
                .Include(a => a.Asset).ThenInclude(a => a.CatalogItem)
                .OrderBy(a => a.AssetId)
                .ThenBy(a => a.DisplayOrder)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssetAttributeDto>>(attributes);
        }
    }
}