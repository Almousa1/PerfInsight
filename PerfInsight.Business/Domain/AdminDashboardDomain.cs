using PerfInsight.Business.Domain.Common;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class AdminDashboardDomain : BaseDomain
{
    private readonly EmployeeRepository _empRepo;
    private readonly OrganizationRepository _orgRepo;
    private readonly KPIRepository _kpiRepo;
    private readonly SystemUserRepository _sysUserRepo;

    public AdminDashboardDomain(EmployeeRepository empRepo, OrganizationRepository orgRepo,
        KPIRepository kpiRepo, SystemUserRepository sysUserRepo)
    {
        _empRepo = empRepo;
        _orgRepo = orgRepo;
        _kpiRepo = kpiRepo;
        _sysUserRepo = sysUserRepo;
    }

    public async Task<Business.ViewModels.AdminDashboardVm> GetDashboardAsync()
    {
        var employees = _empRepo.GetAll();
        var orgs = _orgRepo.GetAll();
        var kpis = _kpiRepo.GetAll();
        var users = _sysUserRepo.GetAll();

        return new Business.ViewModels.AdminDashboardVm
        {
            TotalEmployees = employees.Count(),
            TotalOrganizations = orgs.Count(),
            ApprovedOrganizations = orgs.Count(o => o.Approved),
            PendingOrganizations = orgs.Count(o => !o.Approved),
            InProgressKPIs = kpis.Count(k => k.StatusId == Data.Enums.StatusConstants.Active),
            CompletedKPIs = kpis.Count(k => k.StatusId == Data.Enums.StatusConstants.Completed),
            TotalKPIs = kpis.Count(),
            TotalSystemUsers = users.Count(),
            TotalAdmins = users.Count(u => u.UserRoleId == (int)Data.Enums.UserRole.Admin),
            TotalDevelopers = users.Count(u => u.UserRoleId == (int)Data.Enums.UserRole.Developer),
            TopOrganizations = orgs.OrderByDescending(o => o.EvaluationPeriods?.Count ?? 0).Take(5)
                .Select(o => new Business.ViewModels.OrganizationViewModel
                {
                    guid = o.guid, OrgName = o.OrgName, OrgNameAr = o.OrgNameAr, Approved = o.Approved
                }).ToList()
        };
    }
}
