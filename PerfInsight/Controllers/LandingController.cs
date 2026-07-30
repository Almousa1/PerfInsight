using Microsoft.AspNetCore.Mvc;

namespace PerfInsight.Controllers;

public class LandingController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
