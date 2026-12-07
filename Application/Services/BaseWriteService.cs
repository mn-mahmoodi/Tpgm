using Application.Interfaces.Common;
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
        protected readonly ICurrentUserService? _currentUser;

        protected BaseWriteService(
            IRepository<TEntity, TKey> repository,
            IMapper mapper,
            ILogger logger,
            ICurrentUserService? currentUser = null)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _currentUser = currentUser;
        }

        public virtual async Task<TResultDto> CreateAsync(TCreateDto dto)
        {
            try
            {
                var entity = _mapper.Map<TEntity>(dto);
                ApplyShareableDefaults(entity, isCreate: true);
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

                var oldVisibility = (entity as IShareable)?.Visibility;
                _mapper.Map(dto, entity);
                ApplyShareableDefaults(entity, isCreate: false, oldVisibility);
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

        /// <summary>
        /// تنظیم خودکار فیلدهای IShareable / IOwnedByUnit در صورت وجود کاربر جاری.
        /// </summary>
        protected virtual void ApplyShareableDefaults(TEntity entity, bool isCreate, VisibilityLevel? oldVisibility = null)
        {
            if (_currentUser == null || !typeof(IShareable).IsAssignableFrom(typeof(TEntity)) && !typeof(IOwnedByUnit).IsAssignableFrom(typeof(TEntity)))
                return;

            if (entity is IOwnedByUnit owned && owned.OwnerOrgUnitId == 0 && _currentUser.SelectedOrgUnitId.HasValue)
                owned.OwnerOrgUnitId = _currentUser.SelectedOrgUnitId.Value;

            if (entity is IShareable shareable)
            {
                if (isCreate || (oldVisibility.HasValue && oldVisibility.Value != shareable.Visibility))
                {
                    shareable.VisibilityChangedDate = DateTime.UtcNow;
                    shareable.VisibilityChangedById = _currentUser.UserId;
                }
            }
        }
    }
}
