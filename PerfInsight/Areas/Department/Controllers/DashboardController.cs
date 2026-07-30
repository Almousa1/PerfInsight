using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Department.Controllers;

[Area("Department")]
[Authorize(Roles = "Department")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        var deptId = User.FindFirstValue("DepartmentId");
        return View();
    }
}