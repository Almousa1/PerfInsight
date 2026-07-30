namespace PerfInsight.Data.Models;

public class tblEvaluationPeriod : Common
{
    public int OrganizationId { get; set; }
    public tblOrganization Organization { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string DescriptionAr { get; set; }
    public int? EvaluationCategoryId { get; set; }
    public tblEvaluationCategory EvaluationCategory { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime? EndDate { get; set; }
    public int TotalWeight { get; set; }
    public int StatusId { get; set; }
    public tblStatus Status { get; set; }
    public DateTime PostedAt { get; set; } = DateTime.Now;
    public int CreatedBy { get; set; }
    public ICollection<tblKPI> KPIs { get; set; }
}
