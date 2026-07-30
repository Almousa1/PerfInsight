using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class EmployeeKPIRepository : BaseRepository<tblEmployeeKPI>
{
    public EmployeeKPIRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblEmployeeKPI> GetByEmployeeId(int employeeId)
    {
        return dbSet.Where(ek => ek.EmployeeId == employeeId && !ek.IsDeleted)
            .Include(ek => ek.KPI).ThenInclude(k => k.EvaluationPeriod)
            .Include(ek => ek.Status)
            .Include(ek => ek.Evidences.Where(e => !e.IsDeleted)).ToList();
    }

    public tblEmployeeKPI GetByGuid(Guid guid)
    {
        return dbSet.Include(ek => ek.Employee)
            .Include(ek => ek.KPI).ThenInclude(k => k.EvaluationPeriod)
            .Include(ek => ek.Status)
            .Include(ek => ek.Evidences.Where(e => !e.IsDeleted))
            .FirstOrDefault(ek => ek.guid == guid && !ek.IsDeleted);
    }

    public async Task<bool> HasEmployeeApplied(int employeeId, int kpiId)
    {
        return await dbSet.AnyAsync(ek => ek.EmployeeId == employeeId && ek.KPIId == kpiId && !ek.IsDeleted);
    }
}
