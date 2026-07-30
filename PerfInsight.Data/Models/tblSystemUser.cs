namespace PerfInsight.Data.Models;

public class tblSystemUser : Common
{
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public int? DepartmentId { get; set; }
    public tblDepartment Department { get; set; }
    public int UserRoleId { get; set; }
    public tblUserRole UserRole { get; set; }
    public int? OrganizationId { get; set; }
    public tblOrganization Organization { get; set; }
    public string UserType { get; set; }
}
