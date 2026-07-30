using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class OrganizationRepository : BaseRepository<tblOrganization>
{
    public OrganizationRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblOrganization> GetOrganizations()
    {
        return dbSet.Where(o => !o.IsDeleted && o.IsActive).ToList();
    }

    public tblOrganization GetOrganizationByGuid(Guid guid)
    {
        return dbSet.FirstOrDefault(o => o.guid == guid && !o.IsDeleted && o.IsActive);
    }

    public async Task<bool> IsOrgNameExists(string name, string nameAr)
    {
        return await dbSet.AnyAsync(o => (o.OrgName == name || o.OrgNameAr == nameAr) && !o.IsDeleted);
    }

    public int ApprovedCount() => dbSet.Count(o => o.Approved && !o.IsDeleted);
    public async Task<int> UnApprovedCountAsync() => await dbSet.CountAsync(o => !o.Approved && !o.IsDeleted);
}
