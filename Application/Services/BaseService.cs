using Application.Interfaces.Common;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Core.Attributes;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Reflection;

namespace Application.Services;

/// <summary>
/// سرویس پایه برای عملیات CRUD ساده
/// برای سناریوهای پیچیده‌تر از BaseReadService و BaseWriteService استفاده کنید
/// </summary>
public class BaseService<TEntity, TDto, TListDto, TKey> : IService<TEntity, TDto, TListDto, TKey>
    where TEntity : BaseEntity<TKey>
    where TDto : class
    where TListDto : class
{
    protected readonly IRepository<TEntity, TKey> _repository;
    protected readonly IMapper _mapper;
    protected readonly ILogger<BaseService<TEntity, TDto, TListDto, TKey>> _logger;
    protected readonly ICurrentUserService? _currentUser;

    public BaseService(
        IRepository<TEntity, TKey> repository,
        IMapper mapper,
        ILogger<BaseService<TEntity, TDto, TListDto, TKey>> logger,
        ICurrentUserService? currentUser = null)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _currentUser = currentUser;
    }

    // ================================
    // متدهای خواندن
    // ================================

    /// <summary>
    /// دریافت یک موجودیت با شناسه (با Include خودکار از روی DTO)
    /// </summary>
    public virtual async Task<TDto?> GetByIdAsync(TKey id)
    {
        var entity = await ApplyIncludesFromDto(_repository.Query())
            .FirstOrDefaultAsync(e => e.Id!.Equals(id));

        if (entity == null)
            throw new NotFoundException($"'{GetEntityDisplayName()}' با شناسه {id} یافت نشد.");

        return _mapper.Map<TDto>(entity);
    }

    /// <summary>
    /// دریافت یک موجودیت با ProjectTo (سریع‌تر برای DTOهای بزرگ)
    /// </summary>
    public virtual async Task<TDto?> GetByIdAsyncWithProjectTo(TKey id)
    {
        var dto = await _repository.Query()
            .Where(e => e.Id!.Equals(id))
            .ProjectTo<TDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (dto == null)
            throw new NotFoundException($"'{GetEntityDisplayName()}' با شناسه {id} یافت نشد.");

        return dto;
    }

    /// <summary>
    /// دریافت همه موجودیت‌ها (با Include خودکار از روی ListDto)
    /// </summary>
    public virtual async Task<IEnumerable<TListDto>> GetAllAsync()
    {
        var query = _repository.Query();
        query = ApplyIncludesFromDto(query, typeof(TListDto));
        var entities = await query.ToListAsync();
        return _mapper.Map<IEnumerable<TListDto>>(entities);
    }

    /// <summary>
    /// دریافت همه موجودیت‌ها با ProjectTo (عملکرد بهتر)
    /// </summary>
    public virtual async Task<IEnumerable<TListDto>> GetAllAsyncWithProjectTo()
    {
        var dtos = await _repository.Query()
            .ProjectTo<TListDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return dtos;
    }

    /// <summary>
    /// Query با صفحه‌بندی، فیلتر و مرتب‌سازی
    /// </summary>
    public virtual async Task<PagedResult<TListDto>> QueryAsync(QueryParameters parameters)
    {
        var page = Math.Max(1, parameters.Page);
        var size = Math.Clamp(parameters.PageSize, 1, 100);

        var query = _repository.Query().AsNoTracking();

        // اعمال فیلتر
        if (!string.IsNullOrWhiteSpace(parameters.Filter))
            query = ApplyFilter(query, parameters.Filter);

        // اعمال مرتب‌سازی
        query = !string.IsNullOrWhiteSpace(parameters.Sort)
            ? ApplySorting(query, parameters.Sort)
            : query.OrderBy(e => e.Id);

        // Include خودکار از ListDto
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

    // ================================
    // متدهای نوشتن
    // ================================

    /// <summary>
    /// ایجاد موجودیت جدید
    /// </summary>
    public virtual async Task<TDto> CreateAsync(TDto dto)
    {
        var entity = _mapper.Map<TEntity>(dto);

        // اعمال مقادیر پیش‌فرض Shareable/Ownership
        ApplyShareableDefaults(entity, isCreate: true);

        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();

        return _mapper.Map<TDto>(entity);
    }

    /// <summary>
    /// به‌روزرسانی موجودیت موجود
    /// </summary>
    public virtual async Task UpdateAsync(TKey id, TDto dto)
    {
        var existingEntity = await _repository.GetByIdAsync(id);
        if (existingEntity == null)
            throw new NotFoundException($"'{GetEntityDisplayName()}' با شناسه {id} یافت نشد.");

        // ذخیره مقدار قبلی Visibility
        var oldVisibility = (existingEntity as IShareable)?.Visibility;

        // Map DTO to existing entity
        _mapper.Map(dto, existingEntity);

        // اعمال Shareable defaults
        ApplyShareableDefaults(existingEntity, isCreate: false, oldVisibility);

        await _repository.SaveChangesAsync();
    }

    /// <summary>
    /// حذف فیزیکی موجودیت
    /// </summary>
    public virtual async Task DeleteAsync(TKey id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
            throw new NotFoundException($"'{GetEntityDisplayName()}' با شناسه {id} یافت نشد.");

        _repository.Remove(entity);
        await _repository.SaveChangesAsync();
    }

    /// <summary>
    /// حذف نرم موجودیت (SoftDelete)
    /// </summary>
    public virtual async Task SoftDeleteAsync(TKey id)
    {
        await _repository.SoftDeleteAsync(id);
        await _repository.SaveChangesAsync();
    }

    // ================================
    // متدهای کمکی داخلی
    // ================================

    /// <summary>
    /// Include خودکار روابط بر اساس DTO
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query)
        => query.IncludeFromDto(typeof(TDto));

    protected IQueryable<TEntity> ApplyIncludesFromDto(IQueryable<TEntity> query, Type dtoType)
        => query.IncludeFromDto(dtoType);

    /// <summary>
    /// فیلتر متنی روی پراپرتی‌های دارای [AllowFilter]
    /// </summary>
    protected virtual IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, string filter)
    {
        var properties = typeof(TEntity).GetProperties()
            .Where(p => p.GetCustomAttribute<AllowFilterAttribute>() != null)
            .ToArray();

        if (properties.Length == 0)
            return query;

        var parameter = Expression.Parameter(typeof(TEntity), "x");
        Expression? combinedExpression = null;

        foreach (var property in properties)
        {
            var propertyAccess = Expression.Property(parameter, property);
            var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

            // فقط پراپرتی‌های string و primitive را جستجو کنیم
            if (propertyType == typeof(string))
            {
                var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                if (toLowerMethod != null && containsMethod != null)
                {
                    var toLowerProperty = Expression.Call(propertyAccess, toLowerMethod);
                    var toLowerFilter = Expression.Constant(filter.ToLower());
                    var containsExpression = Expression.Call(toLowerProperty, containsMethod, toLowerFilter);

                    combinedExpression = combinedExpression == null
                        ? containsExpression
                        : Expression.OrElse(combinedExpression, containsExpression);
                }
            }
            else if (propertyType.IsPrimitive || propertyType.IsEnum || propertyType == typeof(decimal))
            {
                // تبدیل به string و بررسی
                var toStringMethod = propertyType.GetMethod("ToString", Type.EmptyTypes);
                if (toStringMethod != null)
                {
                    var toStringCall = Expression.Call(propertyAccess, toStringMethod);
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    if (containsMethod != null)
                    {
                        var containsExpression = Expression.Call(toStringCall, containsMethod, Expression.Constant(filter));
                        combinedExpression = combinedExpression == null
                            ? containsExpression
                            : Expression.OrElse(combinedExpression, containsExpression);
                    }
                }
            }
        }

        if (combinedExpression != null)
        {
            var lambda = Expression.Lambda<Func<TEntity, bool>>(combinedExpression, parameter);
            query = query.Where(lambda);
        }

        return query;
    }

    /// <summary>
    /// مرتب‌سازی دینامیک با پشتیبانی از چند فیلد و مرتب‌سازی نزولی
    /// مثال: "Name,-CreateDate,Id"
    /// </summary>
    protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string sort)
    {
        IOrderedQueryable<TEntity>? orderedQuery = null;
        var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        for (var i = 0; i < fields.Length; i++)
        {
            var isDescending = fields[i].StartsWith('-');
            var fieldName = isDescending ? fields[i][1..] : fields[i];

            var property = typeof(TEntity).GetProperty(fieldName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property == null)
                throw new BadRequestException($"فیلد '{fieldName}' برای مرتب‌سازی وجود ندارد.");

            var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

            // فقط انواع قابل مرتب‌سازی
            if (!(propertyType.IsPrimitive || propertyType.IsEnum || propertyType == typeof(string)
                  || propertyType == typeof(decimal) || propertyType == typeof(DateTime)
                  || propertyType == typeof(DateTimeOffset) || propertyType == typeof(Guid)))
            {
                throw new BadRequestException($"مرتب‌سازی بر اساس '{fieldName}' مجاز نیست.");
            }

            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var propertyAccess = Expression.Property(parameter, property);
            var lambda = Expression.Lambda(propertyAccess, parameter);

            var methodName = i == 0
                ? (isDescending ? "OrderByDescending" : "OrderBy")
                : (isDescending ? "ThenByDescending" : "ThenBy");

            var source = i == 0 ? query.Expression : orderedQuery!.Expression;
            var orderByCall = Expression.Call(
                typeof(Queryable),
                methodName,
                new[] { typeof(TEntity), property.PropertyType },
                source,
                Expression.Quote(lambda));

            orderedQuery = (IOrderedQueryable<TEntity>)query.Provider.CreateQuery<TEntity>(orderByCall);
        }

        return orderedQuery ?? query;
    }

    /// <summary>
    /// تنظیم خودکار فیلدهای IShareable / IOwnedByUnit در صورت وجود کاربر جاری
    /// </summary>
    protected virtual void ApplyShareableDefaults(TEntity entity, bool isCreate, VisibilityLevel? oldVisibility = null)
    {
        if (_currentUser == null)
            return;

        // Ownership: فقط در ایجاد و اگر 0 باشد
        if (isCreate && entity is IOwnedByUnit owned && owned.OwnerOrgUnitId == 0)
        {
            if (_currentUser.SelectedOrgUnitId.HasValue)
                owned.OwnerOrgUnitId = _currentUser.SelectedOrgUnitId.Value;
        }

        // Visibility Tracking
        if (entity is IShareable shareable)
        {
            if (isCreate || (oldVisibility.HasValue && oldVisibility.Value != shareable.Visibility))
            {
                shareable.VisibilityChangedDate = DateTime.UtcNow;
                shareable.VisibilityChangedById = _currentUser.UserId;
            }
        }
    }

    /// <summary>
    /// نام نمایشی موجودیت برای پیام‌های خطا
    /// </summary>
    protected virtual string GetEntityDisplayName()
    {
        return typeof(TEntity).Name.Replace("Entity", "");
    }
}
