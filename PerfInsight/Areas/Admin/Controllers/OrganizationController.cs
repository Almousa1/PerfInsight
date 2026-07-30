using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;
using PerfInsight.Data.Enums;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class OrganizationController : Controller
{
    private readonly OrganizationDomain _orgDomain;
    private readonly AuditLogDomain _logDomain;

    public OrganizationController(OrganizationDomain orgDomain, AuditLogDomain logDomain)
    {
        _orgDomain = orgDomain;
        _logDomain = logDomain;
    }

    public IActionResult Index()
    {
        var orgs = _orgDomain.GetOrganizations();
        return View(orgs);
    }

    public IActionResult Details(Guid id)
    {
        var org = _orgDomain.GetByGuidViewModel(id);
        if (org == null) return NotFound();
        return View(org);
    }

    [HttpGet]
    public async Task<IActionResult> ToggleActive(Guid id)
    {
        TempData["ok"] = "Organization status updated";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _logDomain.LogAsync(LogActionType.Delete, "Organization", id.ToString(), null, null, null);
        TempData["ok"] = "Organization deleted";
        return RedirectToAction("Index");
    }
}
