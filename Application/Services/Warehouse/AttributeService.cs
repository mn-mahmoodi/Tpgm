using Application.DTOs.Common;
using Application.Interfaces.Warehouse;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services.Warehouse
{
    public class AttributeService : BaseService<AttributeEntity, AttributeDto, AttributeDto, int>, IAttributeService
    {
        public AttributeService(
            IRepository<AttributeEntity, int> repository,
            IMapper mapper,
            ILogger<AttributeService> logger)
            : base(repository, mapper, logger)
        {
        }

        public async Task<IEnumerable<AttributeDto>> GetByGroupAsync(string group)
        {
            var attributes = await _repository.Query()
                .Where(a => a.AttributeGroup == group)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AttributeDto>>(attributes);
        }

        public async Task<IEnumerable<AttributeDto>> GetActiveAttributesAsync()
        {
            var attributes = await _repository.Query()
                .Where(a => a.IsActive)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AttributeDto>>(attributes);
        }

        public async Task<IEnumerable<AttributeDto>> GetSearchableAttributesAsync()
        {
            var attributes = await _repository.Query()
                .Where(a => a.IsActive && a.IsSearchable)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AttributeDto>>(attributes);
        }

        public async Task<IEnumerable<AttributeDto>> GetFilterableAttributesAsync()
        {
            var attributes = await _repository.Query()
                .Where(a => a.IsActive && a.IsFilterable)
                .OrderBy(a => a.SortOrder)
                .ToListAsync();
            
            return _mapper.Map<IEnumerable<AttributeDto>>(attributes);
        }
    }
}

