namespace PerfInsight.Data.Models;

public class tblKPI : Common
{
    public int EvaluationPeriodId { get; set; }
    public tblEvaluationPeriod EvaluationPeriod { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string DescriptionAr { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Weight { get; set; }
    public int StatusId { get; set; }
    public tblStatus Status { get; set; }
    public int? CompetencyId { get; set; }
    public tblCompetency Competency { get; set; }
    public int? CompetencyLevelId { get; set; }
    public tblCompetencyLevel CompetencyLevel { get; set; }
    public int? PriorityId { get; set; }
    public tblPriority Priority { get; set; }
    public int CreatedBy { get; set; }
    public ICollection<tblEmployeeKPI> EmployeeKPIs { get; set; }
}
