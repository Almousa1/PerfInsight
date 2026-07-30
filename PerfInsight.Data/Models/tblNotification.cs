namespace PerfInsight.Data.Models;

public class tblNotification : Common
{
    public int? OrganizationId { get; set; }
    public int? UserId { get; set; }
    public int? EmployeeId { get; set; }
    public string Message { get; set; }
    public string MessageAr { get; set; }
    public bool IsRead { get; set; } = false;
}
