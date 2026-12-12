using Application.DTOs.Asset;
using Application.Interfaces.Asset;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Asset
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
                .Include(a => a.Asset).ThenInclude(a => a.Catalog)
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
                .Include(a => a.Asset).ThenInclude(a => a.Catalog)
                .OrderBy(a => a.AssetId)
                .ThenBy(a => a.DisplayOrder)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssetAttributeDto>>(attributes);
        }

        public override async Task<AssetAttributeDto> CreateAsync(AssetAttributeDto dto)
        {
            var entity = _mapper.Map<AssetAttributeEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return _mapper.Map<AssetAttributeDto>(entity);
        }

        public override async Task UpdateAsync(int id, AssetAttributeDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new Core.Exceptions.NotFoundException($"ویژگی دارایی با شناسه {id} یافت نشد");

            _mapper.Map(dto, entity);
            await _repository.SaveChangesAsync();
        }

        public override async Task DeleteAsync(int id)
        {
            await _repository.SoftDeleteAsync(id);
            await _repository.SaveChangesAsync();
        }
    }
}
