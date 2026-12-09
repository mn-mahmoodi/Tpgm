using AutoMapper;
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
    public abstract class BaseReadService<TEntity, TListDto, TDetailDto, TKey> : IReadService<TEntity, TListDto, TDetailDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TListDto : class
        where TDetailDto : class
    {
        protected readonly IRepository<TEntity, TKey> _repository;
        protected readonly IMapper _mapper;
        protected readonly ILogger _logger;

        protected BaseReadService(
            IRepository<TEntity, TKey> repository,
            IMapper mapper,
            ILogger logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public virtual async Task<TDetailDto?> GetByIdAsync(TKey id)
        {
            var entity = await ApplyIncludesFromDto(_repository.Query(), typeof(TDetailDto))
                .FirstOrDefaultAsync(e => e.Id!.Equals(id));
            if (entity == null)
                throw new NotFoundException($"'{typeof(TEntity).Name}' با شناسه {id} یافت نشد.");
            return _mapper.Map<TDetailDto>(entity);
        }

        public virtual async Task<IEnumerable<TListDto>> GetAllAsync()
        {
            try
            {
                var query = _repository.Query().AsNoTracking();
                query = ApplyIncludesFromDto(query, typeof(TListDto));
                var entities = await query.ToListAsync();

                var dtos = _mapper.Map<List<TListDto>>(entities);
                await EnrichListAsync(dtos, entities);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting all entities '{typeof(TEntity)}'.");
                throw;
            }
        }

        public virtual async Task<PagedResult<TListDto>> QueryAsync(QueryParameters parameters)
        {
            var page = Math.Max(1, parameters.Page);
            var size = Math.Clamp(parameters.PageSize, 1, 100);

            var query = _repository.Query().AsNoTracking();
            if (!string.IsNullOrEmpty(parameters.Filter)) query = ApplyFilter(query, parameters.Filter);
            query = !string.IsNullOrEmpty(parameters.Sort)
                ? ApplySorting(query, parameters.Sort)
                : query.OrderBy(e => e.Id);
            query = ApplyIncludesFromDto(query, typeof(TListDto));

            var total = await query.CountAsync();
            var entities = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedResult<TListDto>
            {
                Items = _mapper.Map<List<TListDto>>(entities),
                Page = page,
                PageSize = size,
                TotalCount = total
            };
        }

        // hookهای قابل override
        protected virtual IQueryable<TEntity> ApplySearch(IQueryable<TEntity> query, string term)
            => ApplyContainsOnAllowFilterProps(query, term);   // رفتار پیش‌فرض: همان جستجوی فعلی روی propertyهای [AllowFilter]

        protected virtual IQueryable<TEntity> ApplyDefaultOrdering(IQueryable<TEntity> query)
            => query.OrderBy(e => e.Id);

        protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, string filter)
            => ApplyContainsOnAllowFilterProps(query, filter);

        protected virtual Task EnrichListAsync(List<TListDto> items, List<TEntity> entities)
            => Task.CompletedTask;
        // ================================
        //  Include helpers (reused from BaseService)
        // ================================

        protected virtual IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query, Type dtoType) => query.IncludeFromDto(dtoType);




        // ================================
        //  Filter and Sort helpers
        // ================================

        protected virtual IQueryable<TEntity> ApplyContainsOnAllowFilterProps(IQueryable<TEntity> query, string filter)
        {
            var properties = typeof(TEntity).GetProperties()
                .Where(p => p.GetCustomAttribute<Core.Attributes.AllowFilterAttribute>() != null);
            if (!properties.Any()) return query;

            var parameter = global::System.Linq.Expressions.Expression.Parameter(typeof(TEntity), "x");
            global::System.Linq.Expressions.Expression? combinedExpression = null;

            foreach (var property in properties)
            {
                var propertyAccess = global::System.Linq.Expressions.Expression.Property(parameter, property);
                var toStringCall = global::System.Linq.Expressions.Expression.Call(propertyAccess, "ToString", null, null);
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                if (containsMethod != null)
                {
                    var containsExpression = global::System.Linq.Expressions.Expression.Call(toStringCall, containsMethod, global::System.Linq.Expressions.Expression.Constant(filter));
                    combinedExpression = combinedExpression == null
                        ? containsExpression
                        : global::System.Linq.Expressions.Expression.OrElse(combinedExpression, containsExpression);
                }
            }

            if (combinedExpression != null)
            {
                var lambda = global::System.Linq.Expressions.Expression.Lambda<Func<TEntity, bool>>(combinedExpression, parameter);
                query = query.Where(lambda);
            }

            return query;
        }

        protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string sort)
        {
            IOrderedQueryable<TEntity>? ordered = null;
            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            for (var i = 0; i < fields.Length; i++)
            {
                var desc = fields[i].StartsWith('-');
                var name = desc ? fields[i][1..] : fields[i];
                var prop = typeof(TEntity).GetProperty(name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                var t = prop == null ? null : Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (prop == null || !(t!.IsPrimitive || t.IsEnum || t == typeof(string)
                                      || t == typeof(decimal) || t == typeof(DateTime)))
                    throw new BadRequestException($"Sorting by '{name}' is not allowed");

                var p = Expression.Parameter(typeof(TEntity), "x");
                var lambda = Expression.Lambda(Expression.Property(p, prop), p);
                var method = (i == 0
                    ? (desc ? "OrderByDescending" : "OrderBy")
                    : (desc ? "ThenByDescending" : "ThenBy"));
                var source = i == 0 ? query.Expression : ordered!.Expression;
                var call = Expression.Call(typeof(Queryable), method,
                    new[] { typeof(TEntity), prop.PropertyType }, source, Expression.Quote(lambda));
                ordered = (IOrderedQueryable<TEntity>)query.Provider.CreateQuery<TEntity>(call);
            }
            return ordered ?? query;
        }

    }
}
