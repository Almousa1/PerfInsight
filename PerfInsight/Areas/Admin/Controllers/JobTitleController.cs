using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class JobTitleController : Controller
{
    private readonly JobTitleRepository _repo;
    public JobTitleController(JobTitleRepository repo) { _repo = repo; }

    public IActionResult Index() => View(_repo.GetJobTitles());

    public IActionResult Insert() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Insert(tblJobTitle model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Insert(model);
        return RedirectToAction("Index");
    }

    public IActionResult Update(Guid id)
    {
        var item = _repo.Get(filter: j => j.guid == id).FirstOrDefault();
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(tblJobTitle model)
    {
        if (!ModelState.IsValid) return View(model);
        _repo.Update(model);
        return RedirectToAction("Index");
    }

    public IActionResult Delete(Guid id)
    {
        var item = _repo.Get(filter: j => j.guid == id).FirstOrDefault();
        if (item != null) _repo.Delete(item);
        return RedirectToAction("Index");
    }
}
