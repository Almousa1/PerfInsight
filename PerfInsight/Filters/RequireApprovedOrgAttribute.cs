using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PerfInsight.Filters;

public class RequireApprovedOrgAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
            return;

        bool.TryParse(context.HttpContext.User.FindFirst("OrgApproved")?.Value, out var ok);
        if (!ok)
        {
            context.Result = new RedirectToActionResult("Pending", "Login", new { area = "Auth" });
        }
    }
}
