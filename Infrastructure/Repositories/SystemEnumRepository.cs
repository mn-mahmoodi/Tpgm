using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Core.Entities;
using Core.Exceptions;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// پیاده‌سازی مخزن تخصصی SystemEnum
    /// IDENTITY_INSERT فقط روی یک اتصال باز اثر می‌گذارد؛ به همین دلیل اتصال باز نگه داشته می‌شود
    /// و ON/OFF در همان اتصال (پیرامون SaveChanges و در try/finally) اجرا می‌شود
    /// </summary>
    public class SystemEnumRepository : BaseRepository<SystemEnumEntity, int>, ISystemEnumRepository
    {
        public SystemEnumRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<SystemEnumEntity> AddWithManualIdAsync(SystemEnumEntity entity)
        {
            if (entity.Id <= 0)
                throw new BadRequestException("شناسه دستی نامعتبر است");

            var exists = await _dbSet.IgnoreQueryFilters().AnyAsync(e => e.Id == entity.Id);
            if (exists)
                throw new BadRequestException($"رکوردی با شناسه {entity.Id} قبلاً ثبت شده است");

            await _context.Database.OpenConnectionAsync();
            try
            {
                await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.SystemEnums ON");
                try
                {
                    await _dbSet.AddAsync(entity);
                    await _context.SaveChangesAsync();
                }
                finally
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.SystemEnums OFF");
                }
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }

            return entity;
        }

        public async Task<bool> IsReferencedAsync(int id)
        {
            // پیدا کردن همه ستون‌های FK در مدل EF که به جدول SystemEnums ارجاع دارند
            var selfEntityType = _context.Model.FindEntityType(typeof(SystemEnumEntity));
            if (selfEntityType == null)
                return false;

            var referencingForeignKeys = _context.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys()
                    .Where(fk => fk.PrincipalEntityType == selfEntityType)
                    .Select(fk => new { EntityType = t, ForeignKey = fk }))
                .ToList();

            foreach (var item in referencingForeignKeys)
            {
                var fkProperty = item.ForeignKey.Properties[0].PropertyInfo;
                if (fkProperty == null)
                    continue;

                var entityType = item.EntityType.ClrType;

                // EF Core 10 فقط Set<TEntity>() را ارائه می‌دهد؛ فراخوانی Generic با Type انتزاعی
                var setMethod = typeof(DbContext)
                    .GetMethods()
                    .First(m => m.Name == nameof(DbContext.Set)
                                && m.IsGenericMethodDefinition
                                && m.GetParameters().Length == 0)
                    .MakeGenericMethod(entityType);
                var set = setMethod.Invoke(_context, null);

                var parameter = Expression.Parameter(entityType, "e");
                var propertyAccess = Expression.Property(parameter, fkProperty);

                // مقایسه int و int? با یکدیگر
                Expression constant = fkProperty.PropertyType == typeof(int?)
                    ? Expression.Constant((int?)id)
                    : Expression.Constant(id);
                var compare = Expression.Equal(propertyAccess, constant);
                var lambda = Expression.Lambda(compare, parameter);

                var typedAnyAsync = typeof(EntityFrameworkQueryableExtensions)
                    .GetMethods()
                    .First(m => m.Name == nameof(EntityFrameworkQueryableExtensions.AnyAsync)
                                && m.GetParameters().Length == 3
                                && m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>))
                    .MakeGenericMethod(entityType);

                var task = (Task<bool>)typedAnyAsync.Invoke(null, new object[] { set, lambda, CancellationToken.None })!;
                if (await task)
                    return true;
            }

            return false;
        }

        public async Task<int> CountChildrenAsync(int id)
        {
            return await _dbSet.CountAsync(e => e.ParentId == id);
        }
    }
}