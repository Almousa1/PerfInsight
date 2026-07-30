using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class EmployeeRepository : BaseRepository<tblEmployee>
{
    public EmployeeRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblEmployee> GetEmployees()
    {
        return dbSet.Where(e => !e.IsDeleted).Include(e => e.JobTitle).Include(e => e.Department).ToList();
    }

    public tblEmployee GetEmployeeByGuid(Guid guid)
    {
        return dbSet.AsNoTracking().Include(e => e.JobTitle).Include(e => e.Department)
            .FirstOrDefault(e => e.guid == guid && !e.IsDeleted);
    }

    public async Task<tblEmployee> GetByEmployeeIdAsync(int employeeId)
    {
        return await dbSet.Include(e => e.JobTitle).Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == employeeId && !e.IsDeleted);
    }
}
