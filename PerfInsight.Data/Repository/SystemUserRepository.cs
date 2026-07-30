using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class SystemUserRepository : BaseRepository<tblSystemUser>
{
    public SystemUserRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblSystemUser> GetSystemUsers()
    {
        return dbSet.Where(u => !u.IsDeleted && u.IsActive)
            .Include(u => u.UserRole).Include(u => u.Department).Include(u => u.Organization).ToList();
    }

    public tblSystemUser GetSystemUserByGuid(Guid guid)
    {
        return dbSet.AsNoTracking()
            .Include(u => u.UserRole).Include(u => u.Department).Include(u => u.Organization)
            .FirstOrDefault(u => u.guid == guid && !u.IsDeleted);
    }

    public async Task<tblSystemUser> GetByEmailAsync(string email)
    {
        return await dbSet.Include(u => u.UserRole).Include(u => u.Organization)
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive && !u.IsDeleted);
    }
}
