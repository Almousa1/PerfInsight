using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class SettingsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
