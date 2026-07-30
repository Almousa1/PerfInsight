using PerfInsight.Business.Domain.Common;
using PerfInsight.Business.ViewModels;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class LoginDomain : BaseDomain
{
    private readonly PerfInsightUserRepository _userRepo;
    private readonly SystemUserRepository _systemUserRepo;
    private readonly EmployeeRepository _employeeRepo;
    private readonly DepartmentRepository _deptRepo;
    private readonly JobTitleRepository _jobTitleRepo;
    private readonly UserRoleRepository _roleRepo;

    public LoginDomain(PerfInsightUserRepository userRepo, SystemUserRepository systemUserRepo,
        EmployeeRepository employeeRepo, DepartmentRepository deptRepo,
        JobTitleRepository jobTitleRepo, UserRoleRepository roleRepo)
    {
        _userRepo = userRepo;
        _systemUserRepo = systemUserRepo;
        _employeeRepo = employeeRepo;
        _deptRepo = deptRepo;
        _jobTitleRepo = jobTitleRepo;
        _roleRepo = roleRepo;
    }

    public async Task<tblPerfInsightUser> GetAccounts(string email, string password)
    {
        return await _userRepo.VerifyAsync(email, password);
    }

    public async Task<tblSystemUser> GetSystemUserFromPerfInsightAsync(tblPerfInsightUser user)
    {
        if (user.UserType == "Employee")
        {
            var existing = await _employeeRepo.GetByEmployeeIdAsync(user.Id);
            if (existing == null)
            {
                var dept = _deptRepo.Get(filter: d => d.DeptCode == user.DepartmentCode).FirstOrDefault();
                var jobTitle = _jobTitleRepo.Get(filter: j => j.TitleCode == user.JobTitleCode).FirstOrDefault();
                if (dept == null || jobTitle == null)
                    throw new InvalidOperationException("Department or JobTitle not found");

                var employee = new tblEmployee
                {
                    EmployeeCode = user.EmployeeId,
                    JobTitleId = jobTitle.Id,
                    DepartmentId = dept.Id,
                    Phone = user.Phone,
                    Name = user.Name,
                    NameAr = user.NameAr
                };
                await _employeeRepo.InsertAsync(employee);
            }
            return null;
        }

        var sysUser = await _systemUserRepo.GetByEmailAsync(user.Email);
        if (sysUser != null)
        {
            sysUser.Name = user.Name;
            sysUser.NameAr = user.NameAr;
            sysUser.Phone = user.Phone;
            await _systemUserRepo.UpdateAsync(sysUser);
        }
        return sysUser;
    }

    public async Task<string> GetRoleNameByIdAsync(int roleId)
    {
        var role = _roleRepo.GetByID(roleId);
        return role?.RoleName;
    }
}
