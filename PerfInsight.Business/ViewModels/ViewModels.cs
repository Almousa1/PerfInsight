using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using PerfInsight.Resources.Resources;

namespace PerfInsight.Business.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessageResourceName = "Email_Required", ErrorMessageResourceType = typeof(ViewModelsResource))]
    [EmailAddress(ErrorMessageResourceName = "Email_Invalid", ErrorMessageResourceType = typeof(ViewModelsResource))]
    public string Email { get; set; }

    [Required(ErrorMessageResourceName = "Password_Required", ErrorMessageResourceType = typeof(ViewModelsResource))]
    [DataType(DataType.Password)]
    public string Password { get; set; }
}

public class OrgSignUpVm
{
    [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ViewModelsResource))]
    public string OrgName { get; set; }
    public string OrgNameAr { get; set; }
    [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(ViewModelsResource))]
    public string BusinessNumber { get; set; }
    public string Industry { get; set; }
    public string Address { get; set; }
    public string Website { get; set; }
    public IFormFile Logo { get; set; }
}

public class KfuUserViewModel
{
    public Guid guid { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string Phone { get; set; }
    public string DepartmentName { get; set; }
    public string JobTitleName { get; set; }
    public string EmployeeId { get; set; }
    public string UserType { get; set; }
    public bool IsActive { get; set; }
}

public class EmployeeViewModel
{
    public Guid guid { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string EmployeeCode { get; set; }
    public string Phone { get; set; }
    public string DepartmentName { get; set; }
    public string JobTitleName { get; set; }
    public bool IsActive { get; set; }
}

public class OrganizationViewModel
{
    public Guid guid { get; set; }
    public string OrgName { get; set; }
    public string OrgNameAr { get; set; }
    public string BusinessNumber { get; set; }
    public string Industry { get; set; }
    public string Address { get; set; }
    public string LogoUrl { get; set; }
    public string Website { get; set; }
    public bool Approved { get; set; }
}

public class AdminDashboardVm
{
    public int TotalEmployees { get; set; }
    public int TotalOrganizations { get; set; }
    public int ApprovedOrganizations { get; set; }
    public int PendingOrganizations { get; set; }
    public int InProgressKPIs { get; set; }
    public int CompletedKPIs { get; set; }
    public int TotalKPIs { get; set; }
    public int TotalSystemUsers { get; set; }
    public int TotalAdmins { get; set; }
    public int TotalDevelopers { get; set; }
    public List<OrganizationViewModel> TopOrganizations { get; set; }
}

public class EvaluationPeriodVm
{
    public Guid guid { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string DescriptionAr { get; set; }
    public string CategoryName { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime? EndDate { get; set; }
    public int TotalWeight { get; set; }
    public string StatusName { get; set; }
    public int KPICount { get; set; }
}

public class KPIVm
{
    public Guid guid { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string DescriptionAr { get; set; }
    public DateTime Deadline { get; set; }
    public int Weight { get; set; }
    public string StatusName { get; set; }
    public string PriorityName { get; set; }
    public string CompetencyName { get; set; }
}

public class EmployeeDashboardVm
{
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string EmployeeCode { get; set; }
    public string JobTitleName { get; set; }
    public string DepartmentName { get; set; }
    public int TotalKPIs { get; set; }
    public int OngoingKPIs { get; set; }
    public int CompletedKPIs { get; set; }
    public double? AverageScore { get; set; }
    public List<EmployeeKPIVm> CurrentKPIs { get; set; }
    public List<PerformanceScoreVm> Scores { get; set; }
}

public class EmployeeKPIVm
{
    public Guid guid { get; set; }
    public string KPITitle { get; set; }
    public string EvaluationPeriodTitle { get; set; }
    public double? FinalScore { get; set; }
    public string Feedback { get; set; }
    public string StatusName { get; set; }
    public DateTime AppliedAt { get; set; }
}

public class PerformanceScoreVm
{
    public string EvaluationPeriodTitle { get; set; }
    public double OverallScore { get; set; }
    public double ProductivityScore { get; set; }
    public double QualityScore { get; set; }
    public double CollaborationScore { get; set; }
    public double InnovationScore { get; set; }
    public string PerformanceLabel { get; set; }
    public DateTime CalculatedAt { get; set; }
}
