using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Organization.Controllers;

[Area("Organization")]
[Authorize(Roles = "Organization")]
public class EvidenceReviewController : Controller
{
    private readonly EvidenceRepository _repo;
    public EvidenceReviewController(EvidenceRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var evidences = _repo.GetAll().ToList();
        return View(evidences);
    }
}
