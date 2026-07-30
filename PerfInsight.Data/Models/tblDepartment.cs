namespace PerfInsight.Data.Models;

public class tblDepartment : Common
{
    public string DeptName { get; set; }
    public string DeptNameAr { get; set; }
    public string DeptCode { get; set; }
    public ICollection<tblJobTitle> JobTitles { get; set; }
    public ICollection<tblEmployee> Employees { get; set; }
    public ICollection<tblSystemUser> SystemUsers { get; set; }
}
