namespace PerfInsight.Data.Models;

public class tblTemporaryData : Common
{
    public Guid? OrganizationGuid { get; set; }
    public int? UserId { get; set; }
    public string NewOrgName { get; set; }
    public string NewOrgNameAr { get; set; }
    public string NewBusinessNumber { get; set; }
    public string NewAddress { get; set; }
    public string NewWebsite { get; set; }
    public string NewIndustry { get; set; }
    public int? StatusId { get; set; }
    public string NewLogoUrl { get; set; }
}
