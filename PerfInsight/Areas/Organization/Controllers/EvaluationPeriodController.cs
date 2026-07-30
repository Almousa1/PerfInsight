using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class EvaluationPeriodController : Controller
{
    private readonly EvaluationPeriodRepository _repo;
    public EvaluationPeriodController(EvaluationPeriodRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var orgId = int.Parse(User.FindFirstValue("OrganizationId") ?? "0");
        var periods = _repo.GetEvaluationPeriodsForOrg(orgId);
        return View(periods);
    }

    public IActionResult Details(Guid id)
    {
        var period = _repo.GetByGuid(id);
        if (period == null) return NotFound();
        return View(period);
    }
}
