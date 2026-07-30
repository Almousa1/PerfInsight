using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Developer")]
public class UserRoleController : Controller
{
    private readonly UserRoleRepository _repo;
    public UserRoleController(UserRoleRepository repo) { _repo = repo; }

    public IActionResult Index() => View(_repo.GetAll());

    public IActionResult Insert() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Insert(tblUserRole model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Insert(model);
        return RedirectToAction("Index");
    }

    public IActionResult Update(Guid id)
    {
        var item = _repo.Get(filter: r => r.guid == id).FirstOrDefault();
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(tblUserRole model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Update(model);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(Guid id)
    {
        var item = _repo.Get(filter: r => r.guid == id).FirstOrDefault();
        if (item != null) _repo.Delete(item);
        return RedirectToAction("Index");
    }
}
