using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class DashboardController : Controller
{
    private readonly AdminDashboardDomain _dashboardDomain;

    public DashboardController(AdminDashboardDomain dashboardDomain)
    {
        _dashboardDomain = dashboardDomain;
    }

    public async Task<IActionResult> Index()
    {
        var vm = await _dashboardDomain.GetDashboardAsync();
        return View(vm);
    }
}
