using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class PerfInsightUserRepository : BaseRepository<tblPerfInsightUser>
{
    public PerfInsightUserRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblPerfInsightUser> GetUsers()
    {
        return dbSet.Where(u => !u.IsDeleted).ToList();
    }

    public tblPerfInsightUser GetUserByGuid(Guid guid)
    {
        return dbSet.AsNoTracking().FirstOrDefault(u => u.guid == guid && !u.IsDeleted);
    }

    public async Task<tblPerfInsightUser> GetByEmailAsync(string email)
    {
        return await dbSet.FirstOrDefaultAsync(u => u.Email == email && u.IsActive && !u.IsDeleted);
    }

    public async Task<tblPerfInsightUser> VerifyAsync(string email, string password)
    {
        var user = await GetByEmailAsync(email);
        if (user == null) return null;
        return VerifyPassword(password, user.Password) ? user : null;
    }

    public void InsertUser(tblPerfInsightUser user)
    {
        user.Password = HashPassword(user.Password);
        Insert(user);
    }
}
