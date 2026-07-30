using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace PerfInsight.Data.Models;

public class PerfInsightContext : DbContext
{
    public PerfInsightContext() { }
    public PerfInsightContext(DbContextOptions<PerfInsightContext> options) : base(options) { }

    public DbSet<tblPerfInsightUser> tblPerfInsightUsers { get; set; }
    public DbSet<tblSystemUser> tblSystemUsers { get; set; }
    public DbSet<tblEmployee> tblEmployees { get; set; }
    public DbSet<tblOrganization> tblOrganizations { get; set; }
    public DbSet<tblDepartment> tblDepartments { get; set; }
    public DbSet<tblJobTitle> tblJobTitles { get; set; }
    public DbSet<tblEvaluationPeriod> tblEvaluationPeriods { get; set; }
    public DbSet<tblKPI> tblKPIs { get; set; }
    public DbSet<tblEmployeeKPI> tblEmployeeKPIs { get; set; }
    public DbSet<tblEvidence> tblEvidences { get; set; }
    public DbSet<tblPerformanceScore> tblPerformanceScores { get; set; }
    public DbSet<tblUserRole> tblUserRoles { get; set; }
    public DbSet<tblStatus> tblStatuses { get; set; }
    public DbSet<tblPriority> tblPriorities { get; set; }
    public DbSet<tblCompetency> tblCompetencies { get; set; }
    public DbSet<tblCompetencyLevel> tblCompetencyLevels { get; set; }
    public DbSet<tblEvaluationCategory> tblEvaluationCategories { get; set; }
    public DbSet<tblNotification> tblNotifications { get; set; }
    public DbSet<tblAuditLog> tblAuditLogs { get; set; }
    public DbSet<tblTemporaryData> tblTemporaryDatas { get; set; }
    public DbSet<tblEmployeeCompetency> tblEmployeeCompetencies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .Build();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<tblEmployee>()
            .HasOne(e => e.JobTitle)
            .WithMany()
            .HasForeignKey(e => e.JobTitleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblJobTitle>()
            .HasOne(j => j.Department)
            .WithMany(d => d.JobTitles)
            .HasForeignKey(j => j.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblSystemUser>()
            .HasOne(s => s.Department)
            .WithMany(d => d.SystemUsers)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblSystemUser>()
            .HasOne(s => s.Organization)
            .WithMany(o => o.SystemUsers)
            .HasForeignKey(s => s.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblSystemUser>()
            .HasOne(s => s.UserRole)
            .WithMany()
            .HasForeignKey(s => s.UserRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEvaluationPeriod>()
            .HasOne(e => e.Organization)
            .WithMany(o => o.EvaluationPeriods)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEvaluationPeriod>()
            .HasOne(e => e.Status)
            .WithMany()
            .HasForeignKey(e => e.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEvaluationPeriod>()
            .HasOne(e => e.EvaluationCategory)
            .WithMany()
            .HasForeignKey(e => e.EvaluationCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblKPI>()
            .HasOne(k => k.EvaluationPeriod)
            .WithMany(e => e.KPIs)
            .HasForeignKey(k => k.EvaluationPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblKPI>()
            .HasOne(k => k.Status)
            .WithMany()
            .HasForeignKey(k => k.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblKPI>()
            .HasOne(k => k.Competency)
            .WithMany()
            .HasForeignKey(k => k.CompetencyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblKPI>()
            .HasOne(k => k.CompetencyLevel)
            .WithMany()
            .HasForeignKey(k => k.CompetencyLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblKPI>()
            .HasOne(k => k.Priority)
            .WithMany()
            .HasForeignKey(k => k.PriorityId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeKPI>()
            .HasOne(ek => ek.Employee)
            .WithMany(e => e.EmployeeKPIs)
            .HasForeignKey(ek => ek.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeKPI>()
            .HasOne(ek => ek.KPI)
            .WithMany(k => k.EmployeeKPIs)
            .HasForeignKey(ek => ek.KPIId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeKPI>()
            .HasOne(ek => ek.Status)
            .WithMany()
            .HasForeignKey(ek => ek.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEvidence>()
            .HasOne(ev => ev.EmployeeKPI)
            .WithMany(ek => ek.Evidences)
            .HasForeignKey(ev => ev.EmployeeKPIId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEvidence>()
            .HasOne(ev => ev.Status)
            .WithMany()
            .HasForeignKey(ev => ev.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblPerformanceScore>()
            .HasOne(ps => ps.Employee)
            .WithMany()
            .HasForeignKey(ps => ps.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblPerformanceScore>()
            .HasOne(ps => ps.EvaluationPeriod)
            .WithMany()
            .HasForeignKey(ps => ps.EvaluationPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeCompetency>()
            .HasOne(ec => ec.Employee)
            .WithMany(e => e.EmployeeCompetencies)
            .HasForeignKey(ec => ec.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeCompetency>()
            .HasOne(ec => ec.Competency)
            .WithMany()
            .HasForeignKey(ec => ec.CompetencyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<tblEmployeeCompetency>()
            .HasOne(ec => ec.CompetencyLevel)
            .WithMany()
            .HasForeignKey(ec => ec.CompetencyLevelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
