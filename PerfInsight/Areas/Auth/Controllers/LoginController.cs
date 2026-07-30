using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PerfInsight.Business.Domain;
using PerfInsight.Business.ViewModels;
using PerfInsight.Data.Enums;

namespace PerfInsight.Areas.Auth.Controllers;

[Area("Auth")]
[AllowAnonymous]
public class LoginController : Controller
{
    private readonly LoginDomain _loginDomain;
    private readonly UserDomain _userDomain;

    public LoginController(LoginDomain loginDomain, UserDomain userDomain)
    {
        _loginDomain = loginDomain;
        _userDomain = userDomain;
    }

    [HttpGet]
    public IActionResult Index(string returnUrl = null, string required = null, string denied = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return GoHomeByRole();
        }
        ViewBag.ReturnUrl = returnUrl;
        ViewBag.Required = required;
        ViewBag.Denied = denied;
        return View("Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var kfu = await _loginDomain.GetAccounts(vm.Email, vm.Password);
        if (kfu == null)
        {
            ViewData["Failed"] = "Invalid email or password";
            return View(vm);
        }

        try
        {
            var systemUser = await _loginDomain.GetSystemUserFromPerfInsightAsync(kfu);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kfu.guid.ToString()),
                new Claim(ClaimTypes.Name, kfu.Name),
                new Claim("KfuEmail", kfu.Email)
            };

            if (systemUser != null)
            {
                var roleName = await _loginDomain.GetRoleNameByIdAsync(systemUser.UserRoleId);
                claims.Add(new Claim(ClaimTypes.Role, roleName));
                claims.Add(new Claim("RoleId", systemUser.UserRoleId.ToString()));
                claims.Add(new Claim("UserId", systemUser.Id.ToString()));

                if (systemUser.OrganizationId.HasValue)
                {
                    claims.Add(new Claim("OrganizationId", systemUser.OrganizationId.Value.ToString()));
                    claims.Add(new Claim("OrgApproved", systemUser.Organization?.Approved.ToString().ToLower() ?? "false"));
                }
                if (systemUser.DepartmentId.HasValue)
                    claims.Add(new Claim("DepartmentId", systemUser.DepartmentId.Value.ToString()));

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return GoHomeByRole();
            }

            if (kfu.UserType == "Employee")
            {
                claims.Add(new Claim(ClaimTypes.Role, "Employee"));
                claims.Add(new Claim("RoleId", ((int)UserRole.Employee).ToString()));
                claims.Add(new Claim("EmployeeId", kfu.Id.ToString()));

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Dashboard", new { area = "Employee" });
            }

            if (kfu.UserType == "Guest")
            {
                claims.Add(new Claim(ClaimTypes.Role, "Guest"));
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "SignUp", new { area = "Auth" });
            }

            ViewData["Failed"] = "Account not found";
            return View(vm);
        }
        catch (InvalidOperationException ex)
        {
            ViewData["Failed"] = ex.Message;
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpGet]
    public IActionResult Pending()
    {
        return View();
    }

    private IActionResult GoHomeByRole()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        return role switch
        {
            "Admin" or "Developer" => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
            "Organization" => RedirectToAction("Index", "Dashboard", new { area = "Organization" }),
            "Department" => RedirectToAction("Index", "Dashboard", new { area = "Department" }),
            "Employee" => RedirectToAction("Index", "Dashboard", new { area = "Employee" }),
            _ => RedirectToAction("Index", "SignUp", new { area = "Auth" })
        };
    }
}
