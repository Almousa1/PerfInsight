using PerfInsight.Business.Domain.Common;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class EmployeeDashboardDomain : BaseDomain
{
    private readonly EmployeeRepository _empRepo;
    private readonly EmployeeKPIRepository _empKPIRepo;
    private readonly PerformanceScoreRepository _scoreRepo;

    public EmployeeDashboardDomain(EmployeeRepository empRepo, EmployeeKPIRepository empKPIRepo,
        PerformanceScoreRepository scoreRepo)
    {
        _empRepo = empRepo;
        _empKPIRepo = empKPIRepo;
        _scoreRepo = scoreRepo;
    }

    public async Task<Business.ViewModels.EmployeeDashboardVm> GetOverviewAsync(int employeeId)
    {
        var employee = await _empRepo.GetByEmployeeIdAsync(employeeId);
        if (employee == null) return null;

        var empKPIs = _empKPIRepo.GetByEmployeeId(employeeId);
        var scores = _scoreRepo.GetByEmployeeId(employeeId);

        return new Business.ViewModels.EmployeeDashboardVm
        {
            Name = employee.Name,
            NameAr = employee.NameAr,
            EmployeeCode = employee.EmployeeCode,
            JobTitleName = employee.JobTitle?.TitleName,
            DepartmentName = employee.Department?.DeptName,
            TotalKPIs = empKPIs.Count(),
            OngoingKPIs = empKPIs.Count(k => k.StatusId == PerfInsight.Data.Enums.StatusConstants.Active),
            CompletedKPIs = empKPIs.Count(k => k.StatusId == PerfInsight.Data.Enums.StatusConstants.Completed),
            AverageScore = scores.Any() ? scores.Average(s => s.OverallScore) : null,
            CurrentKPIs = empKPIs.Select(ek => new Business.ViewModels.EmployeeKPIVm
            {
                guid = ek.guid,
                KPITitle = ek.KPI?.Title,
                EvaluationPeriodTitle = ek.KPI?.EvaluationPeriod?.Title,
                FinalScore = ek.FinalScore,
                Feedback = ek.Feedback,
                StatusName = ek.Status?.StatusName,
                AppliedAt = ek.AppliedAt
            }).ToList(),
            Scores = scores.Select(s => new Business.ViewModels.PerformanceScoreVm
            {
                EvaluationPeriodTitle = s.EvaluationPeriod?.Title,
                OverallScore = s.OverallScore,
                ProductivityScore = s.ProductivityScore,
                QualityScore = s.QualityScore,
                CollaborationScore = s.CollaborationScore,
                InnovationScore = s.InnovationScore,
                PerformanceLabel = s.PerformanceLabel,
                CalculatedAt = s.CalculatedAt
            }).ToList()
        };
    }
}
