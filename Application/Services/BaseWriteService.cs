using AutoMapper;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public abstract class BaseWriteService<TEntity, TCreateDto, TUpdateDto, TResultDto, TKey> : IWriteService<TEntity, TCreateDto, TUpdateDto, TResultDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TCreateDto : class
        where TUpdateDto : class
        where TResultDto : class
    {
        protected readonly IRepository<TEntity, TKey> _repository;
        protected readonly IMapper _mapper;
        protected readonly ILogger _logger;

        protected BaseWriteService(
            IRepository<TEntity, TKey> repository,
            IMapper mapper,
            ILogger logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public virtual async Task<TResultDto> CreateAsync(TCreateDto dto)
        {
            try
            {
                var entity = _mapper.Map<TEntity>(dto);
                await _repository.AddAsync(entity);
                await _repository.SaveChangesAsync();
                return _mapper.Map<TResultDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating entity '{typeof(TEntity)}'.");
                throw;
            }
        }

        public virtual async Task UpdateAsync(TKey id, TUpdateDto dto)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");

                _mapper.Map(dto, entity);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }

        public virtual async Task DeleteAsync(TKey id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");

                _repository.Remove(entity);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }

        public virtual async Task SoftDeleteAsync(TKey id)
        {
            try
            {
                await _repository.SoftDeleteAsync(id);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error soft-deleting entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }
    }
}
