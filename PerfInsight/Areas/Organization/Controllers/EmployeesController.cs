using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class EmployeesController : Controller
{
    private readonly EmployeeRepository _repo;
    public EmployeesController(EmployeeRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var employees = _repo.GetEmployees();
        return View(employees);
    }
}
