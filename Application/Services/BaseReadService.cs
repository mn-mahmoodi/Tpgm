using System.Reflection;
using AutoMapper;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
            try
            {
                var query = _repository.Query();
                query = ApplyIncludesFromDto(query, typeof(TDetailDto));
                var entity = await query.FirstOrDefaultAsync(e => e.Id.Equals(id));

                if (entity == null)
                    return null;

                return _mapper.Map<TDetailDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }

        public virtual async Task<IEnumerable<TListDto>> GetAllAsync()
        {
            try
            {
                var query = _repository.Query().AsNoTracking();
                query = ApplyIncludesFromDto(query, typeof(TListDto));
                var entities = await query.ToListAsync();
                return _mapper.Map<IEnumerable<TListDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting all entities '{typeof(TEntity)}'.");
                throw;
            }
        }

        public virtual async Task<PagedResult<TListDto>> QueryAsync0000(QueryParameters parameters)
        {
            try
            {
                var query = _repository.Query().AsNoTracking();

                if (!string.IsNullOrEmpty(parameters.Filter))
                    query = ApplyFilter(query, parameters.Filter);
                if (!string.IsNullOrEmpty(parameters.Sort))
                    query = ApplySorting(query, parameters.Sort);

                query = ApplyIncludesFromDto(query, typeof(TListDto));

                var totalCount = await query.CountAsync();
                var entities = await query
                    .Skip((parameters.Page - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync();

                return new PagedResult<TListDto>
                {
                    Items = _mapper.Map<List<TListDto>>(entities),
                    Page = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error querying entities '{typeof(TEntity)}'.");
                throw;
            }
        }


        public virtual async Task<PagedResult<TListDto>> QueryAsync(QueryParameters parameters)
        {
            try
            {
                var page = parameters.Page < 1 ? 1 : parameters.Page;
                var pageSize = parameters.PageSize is < 1 or > 200 ? 20 : parameters.PageSize;

                var query = _repository.Query().AsNoTracking();

                if (!string.IsNullOrEmpty(parameters.Filter))
                    query = ApplyFilter(query, parameters.Filter);
                if (!string.IsNullOrWhiteSpace(parameters.Search))
                    query = ApplySearch(query, parameters.Search.Trim());

                query = !string.IsNullOrEmpty(parameters.Sort)
                    ? ApplySorting(query, parameters.Sort)
                    : ApplyDefaultOrdering(query);

                query = ApplyIncludesFromDto(query, typeof(TListDto));

                var totalCount = await query.CountAsync();
                var entities = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new PagedResult<TListDto>
                {
                    Items = _mapper.Map<List<TListDto>>(entities),
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error querying entities '{typeof(TEntity)}'.");
                throw;
            }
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

        protected virtual IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query, Type dtoType)
        {
            var includePaths = new List<string>();
            includePaths.AddRange(GetCollectionIncludePaths(dtoType));
            includePaths.AddRange(GetSingleNavigationPaths(dtoType));

            foreach (var path in includePaths.Distinct())
            {
                if (IsValidIncludePath(path))
                    query = query.Include(path);
                else
                    _logger.LogWarning($"Invalid include path '{path}' for entity {typeof(TEntity).Name}. Skipped.");
            }

            return query;
        }

        private List<string> GetCollectionIncludePaths(Type dtoType, string currentPath = "", HashSet<Type>? visitedTypes = null)
        {
            if (visitedTypes == null)
                visitedTypes = new HashSet<Type>();
            if (!visitedTypes.Add(dtoType))
                return new List<string>();

            var paths = new List<string>();
            var collectionProps = dtoType.GetProperties()
                .Where(p => p.PropertyType.IsGenericType &&
                            (p.PropertyType.GetGenericTypeDefinition() == typeof(IEnumerable<>) ||
                             p.PropertyType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                             p.PropertyType.GetGenericTypeDefinition() == typeof(List<>)) &&
                            p.PropertyType != typeof(string))
                .ToList();

            foreach (var prop in collectionProps)
            {
                var path = string.IsNullOrEmpty(currentPath) ? prop.Name : $"{currentPath}.{prop.Name}";
                paths.Add(path);
                var elementType = prop.PropertyType.GetGenericArguments().FirstOrDefault();
                if (elementType != null)
                    paths.AddRange(GetCollectionIncludePaths(elementType, path, visitedTypes));
            }

            return paths;
        }

        private List<string> GetSingleNavigationPaths(Type dtoType)
        {
            var paths = new List<string>();
            var entityType = typeof(TEntity);
            var idProperties = dtoType.GetProperties()
                .Where(p => (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?)) &&
                            p.Name.EndsWith("Id") && p.Name != "Id")
                .ToList();

            foreach (var idProp in idProperties)
            {
                var navName = idProp.Name.Substring(0, idProp.Name.Length - 2);
                var navProperty = entityType.GetProperty(navName);
                if (navProperty != null &&
                    navProperty.PropertyType.IsClass &&
                    navProperty.PropertyType != typeof(string) &&
                    !typeof(IEnumerable<>).IsAssignableFrom(navProperty.PropertyType) &&
                    !navProperty.PropertyType.IsGenericType)
                {
                    paths.Add(navName);
                }
            }

            return paths;
        }

        private bool IsValidIncludePath(string path)
        {
            var parts = path.Split('.');
            var currentType = typeof(TEntity);

            foreach (var part in parts)
            {
                var prop = currentType.GetProperty(part);
                if (prop == null) return false;

                var propType = prop.PropertyType;
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
                    currentType = propType.GetGenericArguments().First();
                else if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                    currentType = propType.GetGenericArguments().First();
                else if (propType.IsClass && propType != typeof(string))
                    currentType = propType;
                else
                    return false;
            }

            return true;
        }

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
            var sortFields = sort.Split(',');
            IOrderedQueryable<TEntity>? orderedQuery = null;

            for (int i = 0; i < sortFields.Length; i++)
            {
                var field = sortFields[i].Trim();
                var isDescending = field.StartsWith("-");
                var fieldName = isDescending ? field.Substring(1) : field;

                var property = typeof(TEntity).GetProperty(fieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                //if (property?.GetCustomAttribute<Core.Attributes.AllowSortAttribute>() == null)
                //    throw new Core.Exceptions.BadRequestException($"Sorting by '{fieldName}' is not allowed");

                var parameter = global::System.Linq.Expressions.Expression.Parameter(typeof(TEntity), "x");
                var propertyAccess = global::System.Linq.Expressions.Expression.Property(parameter, property);
                var lambda = global::System.Linq.Expressions.Expression.Lambda(propertyAccess, parameter);

                if (i == 0)
                {
                    var methodName = isDescending ? "OrderByDescending" : "OrderBy";
                    var resultExpression = global::System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
                        new[] { typeof(TEntity), property.PropertyType },
                        query.Expression, global::System.Linq.Expressions.Expression.Quote(lambda));
                    orderedQuery = (IOrderedQueryable<TEntity>)query.Provider.CreateQuery<TEntity>(resultExpression);
                }
                else
                {
                    var methodName = isDescending ? "ThenByDescending" : "ThenBy";
                    var resultExpression = global::System.Linq.Expressions.Expression.Call(typeof(Queryable), methodName,
                        new[] { typeof(TEntity), property.PropertyType },
                        orderedQuery!.Expression, global::System.Linq.Expressions.Expression.Quote(lambda));
                    orderedQuery = (IOrderedQueryable<TEntity>)orderedQuery.Provider.CreateQuery<TEntity>(resultExpression);
                }
            }

            return orderedQuery ?? query;
        }
    }
}
