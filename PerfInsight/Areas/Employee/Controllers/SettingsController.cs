using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Employee.Controllers;

[Area("Employee")]
[Authorize(Roles = "Employee")]
public class SettingsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
