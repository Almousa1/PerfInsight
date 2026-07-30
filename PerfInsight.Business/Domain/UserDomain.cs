using PerfInsight.Business.Domain.Common;
using PerfInsight.Business.ViewModels;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class UserDomain : BaseDomain
{
    private readonly PerfInsightUserRepository _userRepo;

    public UserDomain(PerfInsightUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public List<KfuUserViewModel> GetUsers()
    {
        return _userRepo.GetUsers().Select(u => new KfuUserViewModel
        {
            guid = u.guid, Email = u.Email, Name = u.Name, NameAr = u.NameAr,
            Phone = u.Phone, DepartmentName = u.DepartmentName, JobTitleName = u.JobTitleName,
            EmployeeId = u.EmployeeId, UserType = u.UserType, IsActive = u.IsActive
        }).ToList();
    }

    public KfuUserViewModel GetUserByGuidViewModel(Guid guid)
    {
        var u = _userRepo.GetUserByGuid(guid);
        if (u == null) return null;
        return new KfuUserViewModel
        {
            guid = u.guid, Email = u.Email, Name = u.Name, NameAr = u.NameAr,
            Phone = u.Phone, DepartmentName = u.DepartmentName, JobTitleName = u.JobTitleName,
            EmployeeId = u.EmployeeId, UserType = u.UserType, IsActive = u.IsActive
        };
    }
}
