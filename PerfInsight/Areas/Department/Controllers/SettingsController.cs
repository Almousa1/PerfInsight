using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Department.Controllers;

[Area("Department")]
[Authorize(Roles = "Department")]
public class SettingsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
