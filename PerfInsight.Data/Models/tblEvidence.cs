namespace PerfInsight.Data.Models;

public class tblEvidence : Common
{
    public int EmployeeKPIId { get; set; }
    public tblEmployeeKPI EmployeeKPI { get; set; }
    public string OriginalFileName { get; set; }
    public string StoredFileName { get; set; }
    public string ContentType { get; set; }
    public string FileExtension { get; set; }
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; }
    public int StatusId { get; set; }
    public tblStatus Status { get; set; }
    public string ReviewNote { get; set; }
    public int? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
