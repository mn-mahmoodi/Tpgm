using Application.Interfaces.Common;
﻿using AutoMapper;
using AutoMapper.QueryableExtensions;
using Core.Attributes;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;
using System.Reflection;

namespace Application.Services
{
    public class BaseService<TEntity, TDto, ListDto, TKey> : IService<TEntity, TDto, ListDto, TKey>
        where TEntity : BaseEntity<TKey>
        where TDto : class
        where ListDto : class
    {
        protected readonly IRepository<TEntity, TKey> _repository;
        protected readonly IMapper _mapper;
        protected readonly ILogger<BaseService<TEntity, TDto, ListDto, TKey>> _logger;
        protected readonly ICurrentUserService? _currentUser;

        public BaseService(
            IRepository<TEntity, TKey> repository,
            IMapper mapper,
            ILogger<BaseService<TEntity, TDto, ListDto, TKey>> logger,
            ICurrentUserService? currentUser = null)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _currentUser = currentUser;
        }

        // ================================
        //  متدهای اصلی
        // ================================

        public virtual async Task<TDto?> GetByIdAsync(TKey id)
        {
            try
            {
                var query = _repository.Query();
                query = ApplyIncludesFromDto(query);
                var entity = await query.FirstOrDefaultAsync(e => e.Id.Equals(id));
                                  //.AsSplitQuery()

                if (entity == null)
                    throw new BadRequestException("Entity Not Found");
                return _mapper.Map<TDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }

        public virtual async Task<TDto?> GetByIdAsyncWithProjectTo(TKey id)
        {
            try
            {
                var query = _repository.Query();
                var dto = await query
                    .Where(e => e.Id.Equals(id))
                    .ProjectTo<TDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting entity '{typeof(TEntity)}' with key '{id}'.");
                throw;
            }
        }

        public virtual async Task<IEnumerable<ListDto>> GetAllAsync()
        {
            var query = _repository.Query();
            query = ApplyIncludesFromDto(query, typeof(ListDto));
            var entities = await query.ToListAsync();
            return _mapper.Map<IEnumerable<ListDto>>(entities);
        }

        public virtual async Task<IEnumerable<ListDto>> GetAllAsyncWithProjectTo()
        {
            var query = _repository.Query();
            var dtos = await query
                .ProjectTo<ListDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
            return dtos;
        }

        // ================================
        //  شناسایی و بارگذاری روابط بر اساس Dto
        // ================================

        /// <summary>
        /// بارگذاری تمام روابط (از نوع IEnumerable) که در Dto تعریف شده‌اند.
        /// روابط تو در تو (مثلاً ReportItems.EquipmentStatuses) نیز بارگذاری می‌شوند.
        /// </summary>
        protected virtual IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query)
        {
            return ApplyIncludesFromDto(query, typeof(TDto));
        }

        protected IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query, Type dtoType)
        {
            var includePaths = new List<string>();

            // 1. مسیرهای مجموعه‌ها (همان روش قبلی)
            includePaths.AddRange(GetCollectionIncludePaths(dtoType));

            // 2. مسیرهای ناوبری تک‌ارزش بر اساس فیلدهای Id
            includePaths.AddRange(GetSingleNavigationPaths(dtoType));

            // 3. اعمال Includeها
            foreach (var path in includePaths.Distinct())
            {
                if (IsValidIncludePath(path))
                {
                    query = query.Include(path);
                }
                else
                {
                    _logger.LogWarning($"Invalid include path '{path}' for entity {typeof(TEntity).Name}. Skipped.");
                }
            }

            return query;
        }

        /// <summary>
        /// استخراج مسیرهای Include برای خواص مجموعه (IEnumerable) از DTO
        /// </summary>
        private List<string> GetCollectionIncludePaths(Type dtoType, string currentPath = "", HashSet<Type>? visitedTypes = null)
        {
            // همان متد قبلی GetIncludePaths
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
                {
                    paths.AddRange(GetCollectionIncludePaths(elementType, path, visitedTypes));
                }
            }

            return paths;
        }

        /// <summary>
        /// استخراج مسیرهای Include برای ناوبری‌های تک‌ارزش (مثلاً ShiftEngineer) بر اساس فیلدهای Id در DTO
        /// </summary>
        private List<string> GetSingleNavigationPaths(Type dtoType)
        {
            var paths = new List<string>();
            var entityType = typeof(TEntity);

            // همه خواص از نوع int یا int? که به Id ختم می‌شوند (به جز Id اصلی)
            var idProperties = dtoType.GetProperties()
                .Where(p => (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?)) &&
                            p.Name.EndsWith("Id") &&
                            p.Name != "Id")
                .ToList();

            foreach (var idProp in idProperties)
            {
                // نام ناوبری احتمالی: ShiftEngineerId → ShiftEngineer
                var navName = idProp.Name.Substring(0, idProp.Name.Length - 2); // حذف "Id"
                var navProperty = entityType.GetProperty(navName);

                if (navProperty != null &&
                    navProperty.PropertyType.IsClass &&
                    navProperty.PropertyType != typeof(string) &&
                    !typeof(IEnumerable<>).IsAssignableFrom(navProperty.PropertyType) &&
                    !navProperty.PropertyType.IsGenericType) // ناوبری تک‌ارزش
                {
                    paths.Add(navName);
                }
            }

            return paths;
        }

        protected virtual IQueryable<TEntity> ApplyIncludesFromDto0000000(IQueryable<TEntity> query)
        {
            var includePaths = GetIncludePaths(typeof(TDto));
            foreach (var path in includePaths)
            {
                // فقط مسیرهای معتبر را Include کن
                if (IsValidIncludePath(path))
                {
                    query = query.Include(path);
                }
                else
                {
                    _logger.LogWarning($"Invalid include path '{path}' for entity {typeof(TEntity).Name}. Skipped.");
                }
            }
            return query;
        }


        /// <summary>
        /// تولید لیستی از مسیرهای نقطه‌دار برای تمام خواص IEnumerable در Dto و زیرمجموعه‌های آن.
        /// با استفاده از HashSet برای جلوگیری از حلقه‌های بی‌نهایت (Self-Reference).
        /// </summary>
        private List<string> GetIncludePaths(Type dtoType, string currentPath = "", HashSet<Type>? visitedTypes = null)
        {
            if (visitedTypes == null)
                visitedTypes = new HashSet<Type>();

            // اگر این نوع قبلاً پردازش شده باشد، از بازگشت بیشتر جلوگیری می‌کنیم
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

                // بارگذاری تو در تو: نوع عنصر را استخراج می‌کنیم
                var elementType = prop.PropertyType.GetGenericArguments().FirstOrDefault();
                if (elementType != null)
                {
                    // مسیرهای داخلی را نیز اضافه می‌کنیم (با ارسال HashSet به‌روز شده)
                    paths.AddRange(GetIncludePaths(elementType, path, visitedTypes));
                }
            }

            return paths;
        }

        // ================================
        //  سایر متدهای سرویس (بدون تغییر)
        // ================================

        public virtual async Task<TDto> CreateAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            ApplyShareableDefaults(entity, isCreate: true);
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return _mapper.Map<TDto>(entity);
        }

        public virtual async Task UpdateAsync(TKey id, TDto dto)
        {
            var existingEntity = await _repository.GetByIdAsync(id);
            if (existingEntity == null)
                throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
            var oldVisibility = (existingEntity as IShareable)?.Visibility;
            _mapper.Map(dto, existingEntity);
            ApplyShareableDefaults(existingEntity, isCreate: false, oldVisibility);

            //// جلوگیری از تغییر Id
            //var idProperty = typeof(TEntity).GetProperty("Id");
            //if (idProperty != null && idProperty.CanWrite)
            //{
            //    idProperty.SetValue(existingEntity, id);
            //}

            //_repository.Update(existingEntity);
            //await _repository.UpdateWithKeyProtectionAsync(existingEntity, id);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TKey id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException($"Entity '{typeof(TEntity)}' with key '{id}' was not found.");
            _repository.Remove(entity);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task SoftDeleteAsync(TKey id)
        {
            await _repository.SoftDeleteAsync(id);
            await _repository.SaveChangesAsync();
        }

        public virtual async Task<PagedResult<ListDto>> QueryAsync(QueryParameters parameters)
        {
            var query = _repository.Query().AsNoTracking();

            // اعمال فیلتر و مرتب‌سازی
            if (!string.IsNullOrEmpty(parameters.Filter))
                query = ApplyFilter(query, parameters.Filter);
            if (!string.IsNullOrEmpty(parameters.Sort))
                query = ApplySorting(query, parameters.Sort);
            query = ApplyIncludesFromDto(query, typeof(ListDto));

            var totalCount = await query.CountAsync();
            var entities = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<ListDto>
            {
                Items = _mapper.Map<List<ListDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        public virtual async Task<PagedResult<TDto>> QueryAsync000000(QueryParameters parameters)
        {
            var query = _repository.Query();

            if (!string.IsNullOrEmpty(parameters.Include))
            {
                foreach (var include in parameters.Include.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    query = query.Include(include.Trim());
            }

            if (!string.IsNullOrEmpty(parameters.Filter))
                query = ApplyFilter(query, parameters.Filter);

            if (!string.IsNullOrEmpty(parameters.Sort))
                query = ApplySorting(query, parameters.Sort);

            var totalCount = await query.CountAsync();
            var entities = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<TDto>
            {
                Items = _mapper.Map<List<TDto>>(entities),
                Page = parameters.Page,
                PageSize = parameters.PageSize,
                TotalCount = totalCount
            };
        }

        // ================================
        //  متدهای کمکی (فیلتر و مرتب‌سازی)
        // ================================

        protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, string filter)
        {
            // پیاده‌سازی مشابه قبل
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
            // پیاده‌سازی مشابه قبل
            var sortFields = sort.Split(',');
            IOrderedQueryable<TEntity>? orderedQuery = null;

            for (int i = 0; i < sortFields.Length; i++)
            {
                var field = sortFields[i].Trim();
                var isDescending = field.StartsWith("-");
                var fieldName = isDescending ? field.Substring(1) : field;

                var property = typeof(TEntity).GetProperty(fieldName);
                //if (property?.GetCustomAttribute<AllowSortAttribute>() == null)
                //    throw new BadRequestException($"Sorting by '{fieldName}' is not allowed");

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



        /// <summary>
        /// بررسی می‌کند که آیا یک مسیر نقطه‌دار در Entity معتبر است یا خیر.
        /// </summary>
        private bool IsValidIncludePath(string path)
        {
            var parts = path.Split('.');
            var currentType = typeof(TEntity);

            foreach (var part in parts)
            {
                var prop = currentType.GetProperty(part);
                if (prop == null)
                    return false;

                // اگر Navigation Property نباشد، نمی‌توانیم ادامه دهیم
                if (!IsNavigationProperty(prop))
                    return false;

                // نوع Navigation Property را برای بخش بعدی استخراج می‌کنیم
                var propType = prop.PropertyType;
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
                {
                    currentType = propType.GetGenericArguments().First();
                }
                else if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                {
                    currentType = propType.GetGenericArguments().First();
                }
                else if (propType.IsClass && propType != typeof(string))
                {
                    currentType = propType;
                }
                else
                {
                    return false; // نوع نامعتبر برای Navigation
                }
            }

            return true;
        }

        /// <summary>
        /// تشخیص اینکه آیا خاصیت یک Navigation Property است یا خیر (با بررسی وجود ForeignKeyAttribute یا InversePropertyAttribute)
        /// </summary>
        private bool IsNavigationProperty(PropertyInfo prop)
        {
            // روش ساده: بررسی کنید آیا خاصیت از نوع کلاس (غیر از string) است یا ICollection<T>
            var propType = prop.PropertyType;
            if (propType == typeof(string))
                return false;

            if (propType.IsClass ||
                (propType.IsGenericType &&
                 (propType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                  propType.GetGenericTypeDefinition() == typeof(IEnumerable<>))))
            {
                // بررسی وجود Attributeهای مربوط به Navigation
                var hasForeignKey = prop.GetCustomAttribute<ForeignKeyAttribute>() != null;
                var hasInverseProperty = prop.GetCustomAttribute<InversePropertyAttribute>() != null;
                var hasNotMapped = prop.GetCustomAttribute<NotMappedAttribute>() != null;

                // اگر NotMapped باشد، Navigation نیست
                if (hasNotMapped)
                    return false;

                // اگر ForeignKey یا InverseProperty دارد، حتماً Navigation است
                if (hasForeignKey || hasInverseProperty)
                    return true;

                // در غیر این صورت، اگر نوع، کلاسی باشد که از BaseEntity ارث‌بری می‌کند، Navigation محسوب می‌شود
                if (typeof(BaseEntity).IsAssignableFrom(propType) ||
                    (propType.IsGenericType && typeof(BaseEntity<>).IsAssignableFrom(propType.GetGenericTypeDefinition())))
                    return true;

                // برای ICollection، نوع داخلی را بررسی می‌کنیم
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
                {
                    var elementType = propType.GetGenericArguments().First();
                    if (typeof(BaseEntity).IsAssignableFrom(elementType) ||
                        typeof(BaseEntity<>).IsAssignableFrom(elementType))
                        return true;
                }
            }

            return false;
        }

        //این متد قبلا در متد Query استفاده شده بود.
        protected virtual IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query, string includeProperties)
        {
            foreach (var includeProperty in includeProperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
            return query;
        }
    


        /// <summary>
        /// تنظیم خودکار فیلدهای IShareable / IOwnedByUnit در صورت وجود کاربر جاری.
        /// </summary>
        protected virtual void ApplyShareableDefaults(TEntity entity, bool isCreate, VisibilityLevel? oldVisibility = null)
        {
            if (_currentUser == null || (!typeof(IShareable).IsAssignableFrom(typeof(TEntity)) && !typeof(IOwnedByUnit).IsAssignableFrom(typeof(TEntity))))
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