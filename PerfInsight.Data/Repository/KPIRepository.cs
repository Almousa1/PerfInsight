using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class KPIRepository : BaseRepository<tblKPI>
{
    public KPIRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblKPI> GetKPIsForEvaluation(int evaluationPeriodId)
    {
        return dbSet.Where(k => k.EvaluationPeriodId == evaluationPeriodId && !k.IsDeleted)
            .Include(k => k.Status).Include(k => k.Priority)
            .Include(k => k.Competency).Include(k => k.CompetencyLevel).ToList();
    }

    public tblKPI GetKPIByGuid(Guid guid)
    {
        return dbSet.Include(k => k.Status).Include(k => k.Priority)
            .Include(k => k.Competency).Include(k => k.CompetencyLevel)
            .Include(k => k.EvaluationPeriod)
            .FirstOrDefault(k => k.guid == guid && !k.IsDeleted);
    }
}
