using AutoMapper;
using Core.Attributes;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Reflection;

namespace Application.Services
{
    public class BaseService<TEntity, TDto, TKey> : IService<TEntity, TDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TDto : class
    {
        protected readonly IRepository<TEntity, TKey> _repository;
        protected readonly IMapper _mapper;
        protected readonly ILogger<BaseService<TEntity, TDto, TKey>> _logger;

        public BaseService(
            IRepository<TEntity, TKey> repository,
            IMapper mapper,
            ILogger<BaseService<TEntity, TDto, TKey>> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public virtual async Task<TDto?> GetByIdAsync(TKey id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    throw new BadRequestException("DeviceType Not Found");

                //throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
               return _mapper.Map<TDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
                throw;
            }
        }

        public virtual async Task<IEnumerable<TDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TDto>>(entities);
        }

        public virtual async Task<TDto> CreateAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return _mapper.Map<TDto>(entity);
        }

        public virtual async Task UpdateAsync(TKey id, TDto dto)
        {
            var existingEntity = await _repository.GetByIdAsync(id);
            if (existingEntity == null)
                throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
            //throw new EntityNotFoundException(typeof(TEntity).Name, id!);

            _mapper.Map(dto, existingEntity);
            _repository.Update(existingEntity);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TKey id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
              throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
            //throw new EntityNotFoundException(typeof(TEntity).Name, id!);

            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task SoftDeleteAsync(TKey id)
        {
            await _repository.SoftDeleteAsync(id);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task<PagedResult<TDto>> QueryAsync(QueryParameters parameters)
        {
            var query = _repository.Query();

            // Apply includes
            if (!string.IsNullOrEmpty(parameters.Include))
            {
                query = ApplyIncludes(query, parameters.Include);
            }

            // Apply filtering
            if (!string.IsNullOrEmpty(parameters.Filter))
            {
                query = ApplyFilter(query, parameters.Filter);
            }

            // Apply sorting
            if (!string.IsNullOrEmpty(parameters.Sort))
            {
                query = ApplySorting(query, parameters.Sort);
            }

            var totalCount = await query.CountAsync();
            var entities = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<TDto>
            {
                Data = _mapper.Map<IEnumerable<TDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        protected virtual IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query, string includeProperties)
        {
            foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
            return query;
        }

        protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, string filter)
        {
            var properties = typeof(TEntity).GetProperties()
                .Where(p => p.GetCustomAttribute<AllowFilterAttribute>() != null);

            if (!properties.Any()) return query;

            var parameter = Expression.Parameter(typeof(TEntity), "x");
            Expression? combinedExpression = null;

            foreach (var property in properties)
            {
                var propertyAccess = Expression.Property(parameter, property);
                var toStringCall = Expression.Call(propertyAccess, "ToString", null, null);
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                if (containsMethod != null)
                {
                    var containsExpression = Expression.Call(toStringCall, containsMethod, Expression.Constant(filter));
                    combinedExpression = combinedExpression == null
                        ? containsExpression
                        : Expression.OrElse(combinedExpression, containsExpression);
                }
            }

            if (combinedExpression != null)
            {
                var lambda = Expression.Lambda<Func<TEntity, bool>>(combinedExpression, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string sort)
        {
            var sortFields = sort.Split(',');
            IOrderedQueryable<TEntity>? orderedQuery = null;

            for (int i = 0; i < sortFields.Length; i++)
            {
                var field = sortFields[i].Trim();
                var isDescending = field.StartsWith("-");
                var fieldName = isDescending ? field.Substring(1) : field;

                // Validate sortable property
                var property = typeof(TEntity).GetProperty(fieldName);
                if (property?.GetCustomAttribute<AllowSortAttribute>() == null)
                    throw new BadRequestException($"Sorting by '{fieldName}' is not allowed");

                var parameter = Expression.Parameter(typeof(TEntity), "x");
                var propertyAccess = Expression.Property(parameter, property);
                var lambda = Expression.Lambda(propertyAccess, parameter);

                if (i == 0)
                {
                    var methodName = isDescending ? "OrderByDescending" : "OrderBy";
                    var resultExpression = Expression.Call(typeof(Queryable), methodName,
                        new[] { typeof(TEntity), property.PropertyType },
                        query.Expression, Expression.Quote(lambda));
                    orderedQuery = (IOrderedQueryable<TEntity>)query.Provider.CreateQuery<TEntity>(resultExpression);
                }
                else
                {
                    var methodName = isDescending ? "ThenByDescending" : "ThenBy";
                    var resultExpression = Expression.Call(typeof(Queryable), methodName,
                        new[] { typeof(TEntity), property.PropertyType },
                        orderedQuery!.Expression, Expression.Quote(lambda));
                    orderedQuery = (IOrderedQueryable<TEntity>)orderedQuery.Provider.CreateQuery<TEntity>(resultExpression);
                }
            }

            return orderedQuery ?? query;
        }
    }
}