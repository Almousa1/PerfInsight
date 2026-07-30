using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;

namespace PerfInsight.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Developer")]
public class NotificationsController : Controller
{
    private readonly NotificationDomain _notifDomain;

    public NotificationsController(NotificationDomain notifDomain)
    {
        _notifDomain = notifDomain;
    }

    [HttpGet]
    public IActionResult Latest()
    {
        var userId = int.Parse(User.FindFirstValue("UserId") ?? "0");
        var notifications = _notifDomain.GetUserNotifications(userId);
        var unread = notifications.Count(n => !n.IsRead);
        return Json(new { notifications, unread });
    }

    [HttpPost]
    public IActionResult MarkAllRead()
    {
        return Json(new { success = true });
    }
}
