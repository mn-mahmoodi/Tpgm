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

        public virtual async Task<TEntity?> GetByIdAsync(TKey id) => await _dbSet.FindAsync(id);

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbSet.ToListAsync();

        public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.Where(predicate).ToListAsync();

        public virtual async Task AddAsync(TEntity entity) => await _dbSet.AddAsync(entity);

        public virtual async Task AddRangeAsync(IEnumerable<TEntity> entities) => await _dbSet.AddRangeAsync(entities);

        public virtual void Update(TEntity entity) => _dbSet.Update(entity);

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