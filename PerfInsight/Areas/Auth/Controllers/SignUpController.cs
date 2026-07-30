using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;
using PerfInsight.Business.ViewModels;

namespace PerfInsight.Areas.Auth.Controllers;

[Area("Auth")]
[AllowAnonymous]
public class SignUpController : Controller
{
    private readonly OrganizationDomain _orgDomain;
    private readonly AuditLogDomain _logDomain;

    public SignUpController(OrganizationDomain orgDomain, AuditLogDomain logDomain)
    {
        _orgDomain = orgDomain;
        _logDomain = logDomain;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(OrgSignUpVm vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        TempData["SwalCode"] = "OrgRegistered";
        return RedirectToAction("Index", "Login", new { area = "Auth" });
    }
}
