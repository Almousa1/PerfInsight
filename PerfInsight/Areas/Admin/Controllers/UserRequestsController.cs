using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class UserRequestsController : Controller
{
    private readonly SystemUserRepository _repo;
    public UserRequestsController(SystemUserRepository repo) { _repo = repo; }

    public IActionResult Index()
    {
        var users = _repo.Get(u => !u.IsActive).ToList();
        return View(users);
    }
}
