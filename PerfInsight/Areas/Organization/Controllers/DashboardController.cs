using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class DashboardController : Controller
{
    private readonly OrganizationDomain _orgDomain;

    public DashboardController(OrganizationDomain orgDomain)
    {
        _orgDomain = orgDomain;
    }

    public IActionResult Index()
    {
        return View();
    }
}