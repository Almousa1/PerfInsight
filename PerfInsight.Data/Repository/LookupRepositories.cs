using PerfInsight.Data.Models;
using PerfInsight.Data.Repository.Common;

namespace PerfInsight.Data.Repository;

public class UserRoleRepository : BaseRepository<tblUserRole>
{
    public UserRoleRepository(PerfInsightContext context) : base(context) { }
}

public class StatusRepository : BaseRepository<tblStatus>
{
    public StatusRepository(PerfInsightContext context) : base(context) { }
}

public class PriorityRepository : BaseRepository<tblPriority>
{
    public PriorityRepository(PerfInsightContext context) : base(context) { }
}

public class CompetencyRepository : BaseRepository<tblCompetency>
{
    public CompetencyRepository(PerfInsightContext context) : base(context) { }
}

public class CompetencyLevelRepository : BaseRepository<tblCompetencyLevel>
{
    public CompetencyLevelRepository(PerfInsightContext context) : base(context) { }
}

public class EvaluationCategoryRepository : BaseRepository<tblEvaluationCategory>
{
    public EvaluationCategoryRepository(PerfInsightContext context) : base(context) { }
}

public class NotificationRepository : BaseRepository<tblNotification>
{
    public NotificationRepository(PerfInsightContext context) : base(context) { }
}

public class AuditLogRepository : BaseRepository<tblAuditLog>
{
    public AuditLogRepository(PerfInsightContext context) : base(context) { }
}

public class TemporaryDataRepository : BaseRepository<tblTemporaryData>
{
    public TemporaryDataRepository(PerfInsightContext context) : base(context) { }
}

public class EmployeeCompetencyRepository : BaseRepository<tblEmployeeCompetency>
{
    public EmployeeCompetencyRepository(PerfInsightContext context) : base(context) { }
}
