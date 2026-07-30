using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using PerfInsight.Business.Domain.Common;
using PerfInsight.Data.Enums;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class AuditLogDomain : BaseDomain
{
    private readonly AuditLogRepository _logRepo;
    private readonly SystemUserRepository _sysUserRepo;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Arabic),
        WriteIndented = false
    };

    public AuditLogDomain(AuditLogRepository logRepo, SystemUserRepository sysUserRepo)
    {
        _logRepo = logRepo;
        _sysUserRepo = sysUserRepo;
    }

    public async Task LogAsync(LogActionType action, string tableName, string affectedRecord, int? userId, object oldValues, object newValues)
    {
        var log = new tblAuditLog
        {
            Action = action.ToString(),
            TableName = tableName,
            AffectedRecord = affectedRecord,
            UserId = userId,
            OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues, JsonOptions) : null,
            NewValues = newValues != null ? JsonSerializer.Serialize(newValues, JsonOptions) : null,
            Timestamp = DateTime.Now
        };
        await _logRepo.InsertAsync(log);
    }
}
