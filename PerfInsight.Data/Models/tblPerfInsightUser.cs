namespace PerfInsight.Data.Models;

public class tblPerfInsightUser : Common
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string DepartmentCode { get; set; }
    public string DepartmentName { get; set; }
    public string JobTitleCode { get; set; }
    public string JobTitleName { get; set; }
    public string EmployeeId { get; set; }
    public string UserType { get; set; }
    public string NationalId { get; set; }
}
