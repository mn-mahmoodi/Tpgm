using Core.Entities;
using Core.Specifications;


namespace Core.Interfaces
{
    public interface IService<TEntity, TDto, ListDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TDto : class
        where ListDto : class
    {
        Task<TDto?> GetByIdAsync(TKey id);
        Task<IEnumerable<ListDto>> GetAllAsync();
        Task<TDto> CreateAsync(TDto dto);
        Task UpdateAsync(TKey id, TDto dto);
        Task DeleteAsync(TKey id);
        Task SoftDeleteAsync(TKey id);
        Task<PagedResult<ListDto>> QueryAsync(QueryParameters parameters);
    }
}