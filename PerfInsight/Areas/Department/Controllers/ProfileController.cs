using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Areas.Department.Controllers;

[Area("Department")]
[Authorize(Roles = "Department")]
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
