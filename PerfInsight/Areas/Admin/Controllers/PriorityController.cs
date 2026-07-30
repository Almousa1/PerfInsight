using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class PriorityController : Controller
{
    private readonly PriorityRepository _repo;
    public PriorityController(PriorityRepository repo) { _repo = repo; }

    public IActionResult Index() => View(_repo.GetAll());

    public IActionResult Insert() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Insert(tblPriority model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Insert(model);
        return RedirectToAction("Index");
    }

    public IActionResult Update(Guid id)
    {
        var item = _repo.Get(filter: p => p.guid == id).FirstOrDefault();
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(tblPriority model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Update(model);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(Guid id)
    {
        var item = _repo.Get(filter: p => p.guid == id).FirstOrDefault();
        if (item != null) _repo.Delete(item);
        return RedirectToAction("Index");
    }
}
