namespace PerfInsight.Data.Models;

public class tblOrganization : Common
{
    public string OrgName { get; set; }
    public string OrgNameAr { get; set; }
    public string BusinessNumber { get; set; }
    public string Industry { get; set; }
    public string Address { get; set; }
    public string LogoUrl { get; set; }
    public string Website { get; set; }
    public bool Approved { get; set; } = false;
    public DateTime? UpdatedAt { get; set; }
    public ICollection<tblSystemUser> SystemUsers { get; set; }
    public ICollection<tblEvaluationPeriod> EvaluationPeriods { get; set; }
}
