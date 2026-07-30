using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;

namespace PerfInsight.Areas.Employee.Controllers;

[Area("Employee")]
[Authorize(Roles = "Employee")]
public class DashboardController : Controller
{
    private readonly EmployeeDashboardDomain _dashDomain;

    public DashboardController(EmployeeDashboardDomain dashDomain)
    {
        _dashDomain = dashDomain;
    }

    public async Task<IActionResult> Index()
    {
        var employeeIdStr = User.FindFirstValue("EmployeeId");
        if (!int.TryParse(employeeIdStr, out var employeeId))
            return RedirectToAction("Index", "Login", new { area = "Auth" });

        var vm = await _dashDomain.GetOverviewAsync(employeeId);
        return View(vm);
    }
}