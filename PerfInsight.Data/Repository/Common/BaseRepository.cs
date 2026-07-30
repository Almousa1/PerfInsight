using System.Linq.Expressions;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;

namespace PerfInsight.Data.Repository.Common;

public class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : Models.Common
{
    internal PerfInsightContext context;
    internal DbSet<TEntity> dbSet;

    public BaseRepository(PerfInsightContext context)
    {
        this.context = context;
        this.dbSet = context.Set<TEntity>();
    }

    public virtual IEnumerable<TEntity> GetAll()
    {
        return dbSet.Where(e => !e.IsDeleted).ToList();
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await dbSet.Where(e => !e.IsDeleted).ToListAsync();
    }

    public virtual TEntity GetByID(object id)
    {
        return dbSet.Find(id);
    }

    public virtual IQueryable<TEntity> Get(
        Expression<Func<TEntity, bool>> filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        string includeProperties = "")
    {
        IQueryable<TEntity> query = dbSet.Where(e => !e.IsDeleted);
        if (filter != null) query = query.Where(filter);
        foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }
        if (orderBy != null) return orderBy(query);
        return query;
    }

    public virtual void Insert(TEntity entity)
    {
        dbSet.Add(entity);
        context.SaveChanges();
    }

    public virtual async Task InsertAsync(TEntity entity)
    {
        await dbSet.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public virtual void Update(TEntity entity)
    {
        dbSet.Attach(entity);
        context.Entry(entity).State = EntityState.Modified;
        context.SaveChanges();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        dbSet.Attach(entity);
        context.Entry(entity).State = EntityState.Modified;
        await context.SaveChangesAsync();
    }

    public virtual void Delete(object id)
    {
        TEntity entity = dbSet.Find(id);
        Delete(entity);
    }

    public virtual void Delete(TEntity entity)
    {
        if (entity == null) return;
        entity.IsDeleted = true;
        entity.IsActive = false;
        context.Entry(entity).State = EntityState.Modified;
        context.SaveChanges();
    }

    public virtual async Task SoftDeleteRangeAsync(IEnumerable<TEntity> entities)
    {
        foreach (var entity in entities)
        {
            entity.IsDeleted = true;
            entity.IsActive = false;
            context.Entry(entity).State = EntityState.Modified;
        }
        await context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        if (entity == null) return;
        dbSet.Remove(entity);
        await context.SaveChangesAsync();
    }

    public string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(32);
        byte[] hashBytes = new byte[48];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 32);
        return Convert.ToBase64String(hashBytes);
    }

    public bool VerifyPassword(string password, string storedHash)
    {
        byte[] hashBytes = Convert.FromBase64String(storedHash);
        byte[] salt = new byte[16];
        Array.Copy(hashBytes, 0, salt, 0, 16);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(32);
        return CryptographicOperations.FixedTimeEquals(hash, hashBytes.AsSpan(16, 32));
    }
}
