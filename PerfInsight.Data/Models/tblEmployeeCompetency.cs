namespace PerfInsight.Data.Models;

public class tblEmployeeCompetency : Common
{
    public int EmployeeId { get; set; }
    public tblEmployee Employee { get; set; }
    public int CompetencyId { get; set; }
    public tblCompetency Competency { get; set; }
    public int CompetencyLevelId { get; set; }
    public tblCompetencyLevel CompetencyLevel { get; set; }
}
