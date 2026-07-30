using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Department.Controllers;

[Area("Department")]
[Authorize(Roles = "Department")]
public class PerformanceReportsController : Controller
{
    private readonly PerformanceScoreRepository _repo;
    public PerformanceReportsController(PerformanceScoreRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var scores = _repo.GetAll().ToList();
        return View(scores);
    }
}
