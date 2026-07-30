using PerfInsight.Business.Domain.Common;
using PerfInsight.Data.Models;
using PerfInsight.Data.Repository;

namespace PerfInsight.Business.Domain;

public class NotificationDomain : BaseDomain
{
    private readonly NotificationRepository _notifRepo;

    public NotificationDomain(NotificationRepository notifRepo)
    {
        _notifRepo = notifRepo;
    }

    public async Task InsertNotificationForEmployee(int employeeId, string message, string messageAr)
    {
        var notif = new tblNotification
        {
            EmployeeId = employeeId, Message = message, MessageAr = messageAr
        };
        await _notifRepo.InsertAsync(notif);
    }

    public async Task NotifyOrgUsers(int orgId, string message, string messageAr)
    {
        var notif = new tblNotification
        {
            OrganizationId = orgId, Message = message, MessageAr = messageAr
        };
        await _notifRepo.InsertAsync(notif);
    }

    public List<tblNotification> GetUserNotifications(int userId)
    {
        return _notifRepo.Get(filter: n => n.UserId == userId, orderBy: q => q.OrderByDescending(n => n.CreationDate)).Take(8).ToList();
    }

    public List<tblNotification> GetEmployeeNotifications(int employeeId)
    {
        return _notifRepo.Get(filter: n => n.EmployeeId == employeeId, orderBy: q => q.OrderByDescending(n => n.CreationDate)).Take(8).ToList();
    }

    public string GetLocalizedMessage(tblNotification n, string culture)
    {
        return culture == "ar" ? n.MessageAr ?? n.Message : n.Message ?? n.MessageAr;
    }
}
