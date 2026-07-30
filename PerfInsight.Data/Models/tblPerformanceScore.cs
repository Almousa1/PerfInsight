namespace PerfInsight.Data.Models;

public class tblPerformanceScore : Common
{
    public int EmployeeId { get; set; }
    public tblEmployee Employee { get; set; }
    public int EvaluationPeriodId { get; set; }
    public tblEvaluationPeriod EvaluationPeriod { get; set; }
    public double OverallScore { get; set; }
    public double ProductivityScore { get; set; }
    public double QualityScore { get; set; }
    public double CollaborationScore { get; set; }
    public double InnovationScore { get; set; }
    public string PerformanceLabel { get; set; }
    public DateTime CalculatedAt { get; set; } = DateTime.Now;
}
