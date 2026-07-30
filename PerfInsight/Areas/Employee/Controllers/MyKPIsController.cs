using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Employee.Controllers;

[Area("Employee")]
[Authorize(Roles = "Employee")]
public class MyKPIsController : Controller
{
    private readonly EmployeeKPIRepository _repo;
    public MyKPIsController(EmployeeKPIRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var employeeId = int.Parse(User.FindFirstValue("EmployeeId") ?? "0");
        var kpis = _repo.GetByEmployeeId(employeeId);
        return View(kpis);
    }
}
