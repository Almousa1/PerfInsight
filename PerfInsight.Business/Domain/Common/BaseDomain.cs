using PerfInsight.Data.Models;

namespace PerfInsight.Business.Domain.Common;

public class BaseDomain
{
    private PerfInsightContext context;
    internal PerfInsightContext _context
    {
        get
        {
            if (context == null) context = new PerfInsightContext();
            return context;
        }
    }
}
