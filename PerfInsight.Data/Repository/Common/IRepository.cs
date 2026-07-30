using System.Linq.Expressions;
using PerfInsight.Data.Models;

namespace PerfInsight.Data.Repository.Common;

public interface IRepository<TEntity> where TEntity : Models.Common
{
    IEnumerable<TEntity> GetAll();
    Task<IEnumerable<TEntity>> GetAllAsync();
    TEntity GetByID(object id);
    IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> filter = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
        string includeProperties = "");
    void Insert(TEntity entity);
    Task InsertAsync(TEntity entity);
    void Update(TEntity entity);
    Task UpdateAsync(TEntity entity);
    void Delete(object id);
    void Delete(TEntity entity);
    Task SoftDeleteRangeAsync(IEnumerable<TEntity> entities);
    Task DeleteAsync(TEntity entity);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
