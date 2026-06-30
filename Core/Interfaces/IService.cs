using Core.Entities;
using Core.Specifications;


namespace Core.Interfaces
{
    public interface IService<TEntity, TDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TDto : class
    {
        Task<TDto?> GetByIdAsync(TKey id);
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto> CreateAsync(TDto dto);
        Task UpdateAsync(TKey id, TDto dto);
        Task DeleteAsync(TKey id);
        Task SoftDeleteAsync(TKey id);
        Task<PagedResult<TDto>> QueryAsync(QueryParameters parameters);
    }
}