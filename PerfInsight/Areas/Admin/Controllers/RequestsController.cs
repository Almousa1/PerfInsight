using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class RequestsController : Controller
{
    private readonly TemporaryDataRepository _repo;
    public RequestsController(TemporaryDataRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var requests = _repo.Get(filter: r => r.StatusId == 2).ToList();
        return View(requests);
    }
}
