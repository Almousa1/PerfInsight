using PerfInsight.Business.Domain.Common;
using PerfInsight.Business.ViewModels;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class OrganizationDomain : BaseDomain
{
    private readonly OrganizationRepository _orgRepo;
    private readonly AuditLogDomain _logDomain;
    private readonly NotificationDomain _notifDomain;

    public OrganizationDomain(OrganizationRepository orgRepo, AuditLogDomain logDomain, NotificationDomain notifDomain)
    {
        _orgRepo = orgRepo;
        _logDomain = logDomain;
        _notifDomain = notifDomain;
    }

    public List<OrganizationViewModel> GetOrganizations()
    {
        return _orgRepo.GetOrganizations().Select(o => new OrganizationViewModel
        {
            guid = o.guid, OrgName = o.OrgName, OrgNameAr = o.OrgNameAr,
            BusinessNumber = o.BusinessNumber, Industry = o.Industry,
            LogoUrl = o.LogoUrl, Approved = o.Approved
        }).ToList();
    }

    public OrganizationViewModel GetByGuidViewModel(Guid guid)
    {
        var o = _orgRepo.GetOrganizationByGuid(guid);
        if (o == null) return null;
        return new OrganizationViewModel
        {
            guid = o.guid, OrgName = o.OrgName, OrgNameAr = o.OrgNameAr,
            BusinessNumber = o.BusinessNumber, Industry = o.Industry,
            LogoUrl = o.LogoUrl, Approved = o.Approved
        };
    }

    public int ApprovedCount() => _orgRepo.ApprovedCount();
    public async Task<int> UnApprovedCountAsync() => await _orgRepo.UnApprovedCountAsync();
}
