using Application.DTOs.Common;
using Core.Entities;
using Core.Interfaces;

namespace Application.Interfaces.Warehouse
{
    public interface IAttributeService : IService<AttributeEntity, AttributeDto, AttributeDto, int>
    {
        Task<IEnumerable<AttributeDto>> GetByGroupAsync(string group);
        Task<IEnumerable<AttributeDto>> GetActiveAttributesAsync();
        Task<IEnumerable<AttributeDto>> GetSearchableAttributesAsync();
        Task<IEnumerable<AttributeDto>> GetFilterableAttributesAsync();
    }
}

