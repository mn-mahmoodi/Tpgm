using Core.Entities;

namespace Core.Interfaces
{
    public interface IWriteService<TEntity, TCreateDto, TUpdateDto, TResultDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TCreateDto : class
        where TUpdateDto : class
        where TResultDto : class
    {
        Task<TResultDto> CreateAsync(TCreateDto dto);
        Task UpdateAsync(TKey id, TUpdateDto dto);
        Task DeleteAsync(TKey id);
        Task SoftDeleteAsync(TKey id);
    }
}
