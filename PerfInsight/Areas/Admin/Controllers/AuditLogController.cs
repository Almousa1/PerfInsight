using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Developer")]
public class AuditLogController : Controller
{
    private readonly AuditLogRepository _logRepo;

    public AuditLogController(AuditLogRepository logRepo)
    {
        _logRepo = logRepo;
    }

    public IActionResult Index(DateTime? startDate, DateTime? endDate, string email)
    {
        var logs = _logRepo.Get(
            filter: l => (!startDate.HasValue || l.Timestamp >= startDate.Value)
                && (!endDate.HasValue || l.Timestamp <= endDate.Value),
            orderBy: q => q.OrderByDescending(l => l.Timestamp))
            .Take(200).ToList();
        return View(logs);
    }
}
