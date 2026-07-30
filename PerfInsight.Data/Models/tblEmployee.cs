namespace PerfInsight.Data.Models;

public class tblEmployee : Common
{
    public string EmployeeCode { get; set; }
    public int JobTitleId { get; set; }
    public tblJobTitle JobTitle { get; set; }
    public int DepartmentId { get; set; }
    public tblDepartment Department { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string Cv { get; set; }
    public ICollection<tblEmployeeKPI> EmployeeKPIs { get; set; }
    public ICollection<tblEmployeeCompetency> EmployeeCompetencies { get; set; }
}
