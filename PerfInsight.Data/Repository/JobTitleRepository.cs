using Microsoft.EntityFrameworkCore;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class JobTitleRepository : BaseRepository<tblJobTitle>
{
    public JobTitleRepository(PerfInsightContext context) : base(context) { }

    public IEnumerable<tblJobTitle> GetJobTitles()
    {
        return dbSet.Where(j => !j.IsDeleted).Include(j => j.Department).ToList();
    }
}
