using Core.Entities;
using Core.Specifications;

namespace Core.Interfaces
{
    public interface IReadService<TEntity, TListDto, TDetailDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TListDto : class
        where TDetailDto : class
    {
        Task<TDetailDto?> GetByIdAsync(TKey id);
        Task<IEnumerable<TListDto>> GetAllAsync();
        Task<PagedResult<TListDto>> QueryAsync(QueryParameters parameters);
    }
}
