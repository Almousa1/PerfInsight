namespace PerfInsight.Data.Models;

public class tblEmployeeKPI : Common
{
    public int EmployeeId { get; set; }
    public tblEmployee Employee { get; set; }
    public int KPIId { get; set; }
    public tblKPI KPI { get; set; }
    public DateTime? StartWorking { get; set; }
    public DateTime? EndWorking { get; set; }
    public double? FinalScore { get; set; }
    public string Feedback { get; set; }
    public int StatusId { get; set; }
    public tblStatus Status { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.Now;
    public ICollection<tblEvidence> Evidences { get; set; }
}
