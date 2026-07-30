using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class PerformanceScoreRepository : BaseRepository<tblPerformanceScore>
{
    public PerformanceScoreRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblPerformanceScore> GetByEmployeeId(int employeeId)
    {
        return Get(filter: ps => ps.EmployeeId == employeeId, includeProperties: "EvaluationPeriod").ToList();
    }

    public IEnumerable<tblPerformanceScore> GetByPeriod(int evaluationPeriodId)
    {
        return Get(filter: ps => ps.EvaluationPeriodId == evaluationPeriodId, includeProperties: "Employee").ToList();
    }
}
