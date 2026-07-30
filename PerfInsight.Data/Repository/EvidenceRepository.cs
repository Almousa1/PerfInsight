using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class EvidenceRepository : BaseRepository<tblEvidence>
{
    public EvidenceRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblEvidence> GetByEmployeeKPIId(int employeeKPIId)
    {
        return dbSet.Where(e => e.EmployeeKPIId == employeeKPIId && !e.IsDeleted)
            .Include(e => e.Status).ToList();
    }
}
