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
            var entity = await ApplyIncludesFromDto(_repository.Query())
                .FirstOrDefaultAsync(e => e.Id!.Equals(id));
            if (entity == null)
                throw new NotFoundException($"'{typeof(TEntity).Name}' با شناسه {id} یافت نشد.");
            return _mapper.Map<TDto>(entity);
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

        protected virtual IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query) => query.IncludeFromDto(typeof(TDto));

        protected IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query, Type dtoType) => query.IncludeFromDto(dtoType);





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
            var page = Math.Max(1, parameters.Page);
            var size = Math.Clamp(parameters.PageSize, 1, 100);

            var query = _repository.Query().AsNoTracking();
            if (!string.IsNullOrEmpty(parameters.Filter)) query = ApplyFilter(query, parameters.Filter);
            query = !string.IsNullOrEmpty(parameters.Sort)
                ? ApplySorting(query, parameters.Sort)
                : query.OrderBy(e => e.Id);
            query = ApplyIncludesFromDto(query, typeof(ListDto));

            var total = await query.CountAsync();
            var entities = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return new PagedResult<ListDto>
            {
                Items = _mapper.Map<List<ListDto>>(entities),
                Page = page,
                PageSize = size,
                TotalCount = total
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