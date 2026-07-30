using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Department.Controllers;

[Area("Department")]
[Authorize(Roles = "Department")]
public class EmployeesController : Controller
{
    private readonly EmployeeRepository _repo;
    public EmployeesController(EmployeeRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var deptId = int.Parse(User.FindFirstValue("DepartmentId") ?? "0");
        var employees = _repo.Get(e => e.DepartmentId == deptId).ToList();
        return View(employees);
    }
}
