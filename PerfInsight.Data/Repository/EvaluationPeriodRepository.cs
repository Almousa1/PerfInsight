using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class EvaluationPeriodRepository : BaseRepository<tblEvaluationPeriod>
{
    public EvaluationPeriodRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblEvaluationPeriod> GetEvaluationPeriodsForOrg(int orgId)
    {
        return dbSet.Where(e => e.OrganizationId == orgId && !e.IsDeleted)
            .Include(e => e.Status).Include(e => e.EvaluationCategory)
            .Include(e => e.KPIs.Where(k => !k.IsDeleted))
            .OrderByDescending(e => e.PostedAt).ToList();
    }

    public tblEvaluationPeriod GetByGuid(Guid guid)
    {
        return dbSet.Include(e => e.Status).Include(e => e.EvaluationCategory)
            .Include(e => e.KPIs.Where(k => !k.IsDeleted))
            .FirstOrDefault(e => e.guid == guid && !e.IsDeleted);
    }
}
