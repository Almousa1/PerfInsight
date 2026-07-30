using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Employee.Controllers;

[Area("Employee")]
[Authorize(Roles = "Employee")]
public class MyPerformanceController : Controller
{
    private readonly PerformanceScoreRepository _repo;
    public MyPerformanceController(PerformanceScoreRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var employeeId = int.Parse(User.FindFirstValue("EmployeeId") ?? "0");
        var scores = _repo.GetByEmployeeId(employeeId);
        return View(scores);
    }
}
