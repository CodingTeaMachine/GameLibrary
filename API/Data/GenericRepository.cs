using System.Data;
using System.Linq.Expressions;
using API.Data.DatabaseConstraints;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query;

namespace API.Data;

public sealed class GenericRepository<TEntity>(GameLibraryDbContext context) where TEntity : class
{
    private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

    public Task<int> CountAsync()
    {
        return _dbSet.CountAsync();
    }

    public Task<int> CountAsync(Expression<Func<TEntity, bool>> filter)
    {
        return _dbSet.CountAsync(filter);
    }

    public Task<bool> AnyAsync()
    {
        return _dbSet.AnyAsync();
    }
    
    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> filter)
    {
        return _dbSet.AnyAsync(filter);
    }

    public Task<List<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        Expression<Func<TEntity, object>>? orderBy = null,
        Expression<Func<TEntity, object>>? orderByDescending = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? includes = null,
        int? skip = null,
        int? take = null)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (skip != null)
            query = query.Skip(skip.Value);

        if (take != null)
            query = query.Take(take.Value);

        if (includes != null)
            query = includes(query);

        if (orderBy != null)
            query = query.OrderBy(orderBy);

        if (orderByDescending != null)
            query = query.OrderByDescending(orderByDescending);

        return query.ToListAsync();
    }

    public Task<TEntity?> FirstAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? includes = null)
    {
        IQueryable<TEntity> query = _dbSet;

        if (includes != null)
        {
            query = includes(query);
        }

        return query.FirstOrDefaultAsync(filter);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="DataException"></exception>
    public ValueTask<TEntity?> GetByIdAsync(int id)
    {
        return _dbSet.FindAsync(id);
    }

    public async Task<EntityEntry<TEntity>> InsertAsync(TEntity entity)
    {
        return await _dbSet.AddAsync(entity);
    }

    public Task InsertManyAsync(IEnumerable<TEntity> entities)
    {
        return _dbSet.AddRangeAsync(entities);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Attach(entity);
        context.Entry(entity).State = EntityState.Modified;
    }

    public void UpdateMany(List<TEntity> entity)
    {
        _dbSet.AttachRange(entity);
        entity.ForEach(entry => context.Entry(entry).State = EntityState.Modified);
    }

    public void Delete(int id)
    {
        TEntity? entity = _dbSet.Find(id);

        switch (entity)
        {
            case null:
                throw new DataException("Could not find entity with id: " + id);
            case ISoftDelete softDeleteEntity:
                softDeleteEntity.DeletedAt = DateTime.UtcNow;
                softDeleteEntity.IsDeleted = true;
                break;
            default:
                Delete(entity);
                break;
        }
    }

    private void Delete(TEntity entity)
    {
        if (context.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }

        _dbSet.Remove(entity);
    }
}