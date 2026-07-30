using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;
using PerfInsight.Business.ViewModels;
using PerfInsight.Data.Enums;
using PerfInsight.Data.Repository;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class EmployeeController : Controller
{
    private readonly EmployeeRepository _empRepo;
    private readonly DepartmentRepository _deptRepo;
    private readonly JobTitleRepository _jobTitleRepo;
    private readonly AuditLogDomain _logDomain;

    public EmployeeController(EmployeeRepository empRepo, DepartmentRepository deptRepo,
        JobTitleRepository jobTitleRepo, AuditLogDomain logDomain)
    {
        _empRepo = empRepo;
        _deptRepo = deptRepo;
        _jobTitleRepo = jobTitleRepo;
        _logDomain = logDomain;
    }

    public IActionResult Index()
    {
        var employees = _empRepo.GetEmployees().Select(e => new EmployeeViewModel
        {
            guid = e.guid, Name = e.Name, NameAr = e.NameAr,
            EmployeeCode = e.EmployeeCode, Phone = e.Phone,
            DepartmentName = e.Department?.DeptName, JobTitleName = e.JobTitle?.TitleName,
            IsActive = e.IsActive
        }).ToList();
        return View(employees);
    }

    public IActionResult Details(Guid id)
    {
        var emp = _empRepo.GetEmployeeByGuid(id);
        if (emp == null) return NotFound();
        var vm = new EmployeeViewModel
        {
            guid = emp.guid, Name = emp.Name, NameAr = emp.NameAr,
            EmployeeCode = emp.EmployeeCode, Phone = emp.Phone,
            DepartmentName = emp.Department?.DeptName, JobTitleName = emp.JobTitle?.TitleName,
            IsActive = emp.IsActive
        };
        return View(vm);
    }
}
