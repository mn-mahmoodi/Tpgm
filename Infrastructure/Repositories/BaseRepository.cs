using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class BaseRepository<TEntity, TKey> : IRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public virtual IQueryable<TEntity> Query() => _dbSet;
        public virtual IQueryable<TEntity> QueryWithDeleted() => _dbSet.IgnoreQueryFilters();

        public virtual async Task<TEntity?> GetByIdAsync(TKey id)
        { 
            var e = await _dbSet.FindAsync(id); 
            return e is { IsDeleted: true } ? null : e; 
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbSet.ToListAsync();

        public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.Where(predicate).ToListAsync();

        public virtual async Task AddAsync(TEntity entity) => await _dbSet.AddAsync(entity);

        public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities) => await _dbSet.AddRangeAsync(entities);

        public virtual void Update(TEntity entity) => _dbSet.Update(entity);

        public async Task UpdateWithKeyProtectionAsync(TEntity entity, TKey key)
        {
            // اگر موجودیت Track نشده است، آن را Attach کنید
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Detached)
            {
                _context.Attach(entity);
                // علامت‌گذاری تمام خواص به‌عنوان Modified
                entry.State = EntityState.Modified;
            }

            // اما کلید اصلی را از تغییر محافظت کنید
            entry.Property(e => e.Id).IsModified = false;

            // اگر کلید اصلی با مقدار ارسالی تطابق ندارد، آن را اصلاح کنید
            if (!entity.Id.Equals(key))
            {
                entity.Id = key;
            }

            await Task.CompletedTask; // ذخیره‌سازی در خود متد SaveChanges انجام می‌شود
        }

        public virtual void Remove(TEntity entity) => _dbSet.Remove(entity);

        public virtual void RemoveRange(IEnumerable<TEntity> entities) => _dbSet.RemoveRange(entities);

        public virtual async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.CountAsync(predicate);

        public virtual async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.AnyAsync(predicate);

        public virtual async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public virtual async Task SoftDeleteAsync(TKey id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                Update(entity);
            }
        }

        public virtual async Task RestoreAsync(TKey id)
        {
            var entity = await _dbSet.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id!.Equals(id));
            if (entity != null)
            {
                entity.IsDeleted = false;
                Update(entity);
            }
        }
    }
}