using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class ProfileController : Controller
{
    public IActionResult Index()
    {
        var name = User.FindFirstValue(ClaimTypes.Name);
        var email = User.FindFirstValue("KfuEmail");
        ViewBag.Name = name;
        ViewBag.Email = email;
        return View();
    }
}
