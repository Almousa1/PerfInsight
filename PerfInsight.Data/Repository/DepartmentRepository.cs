using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class DepartmentRepository : BaseRepository<tblDepartment>
{
    public DepartmentRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblDepartment> GetDepartments() => Get().ToList();
    public tblDepartment GetDepartmentByGuid(Guid guid) => Get(filter: d => d.guid == guid).FirstOrDefault();
}
