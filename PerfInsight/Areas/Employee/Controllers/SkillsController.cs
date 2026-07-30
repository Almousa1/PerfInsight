using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Employee.Controllers;

[Area("Employee")]
[Authorize(Roles = "Employee")]
public class SkillsController : Controller
{
    private readonly EmployeeCompetencyRepository _repo;
    public SkillsController(EmployeeCompetencyRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var employeeId = int.Parse(User.FindFirstValue("EmployeeId") ?? "0");
        var skills = _repo.Get(filter: s => s.EmployeeId == employeeId, includeProperties: "Competency,CompetencyLevel").ToList();
        return View(skills);
    }
}
