namespace PerfInsight.Data.Models;

public class tblJobTitle : Common
{
    public string TitleName { get; set; }
    public string TitleNameAr { get; set; }
    public string TitleCode { get; set; }
    public int DepartmentId { get; set; }
    public tblDepartment Department { get; set; }
}
