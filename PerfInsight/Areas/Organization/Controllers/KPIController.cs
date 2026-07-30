using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class KPIController : Controller
{
    private readonly KPIRepository _repo;
    public KPIController(KPIRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var kpis = _repo.GetAll().ToList();
        return View(kpis);
    }

    public IActionResult Details(Guid id)
    {
        var kpi = _repo.GetKPIByGuid(id);
        if (kpi == null) return NotFound();
        return View(kpi);
    }
}
