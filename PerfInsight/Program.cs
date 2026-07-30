using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Threading.RateLimiting;
using PerfInsight.Business.Domain;
using PerfInsight.Data.Models;
using PerfInsight.Data;
using PerfInsight.Data.Repository;
using PerfInsight.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<PerfInsightContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories (Scoped)
builder.Services.AddScoped<PerfInsightUserRepository>();
builder.Services.AddScoped<SystemUserRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<OrganizationRepository>();
builder.Services.AddScoped<DepartmentRepository>();
builder.Services.AddScoped<JobTitleRepository>();
builder.Services.AddScoped<EvaluationPeriodRepository>();
builder.Services.AddScoped<KPIRepository>();
builder.Services.AddScoped<EmployeeKPIRepository>();
builder.Services.AddScoped<EvidenceRepository>();
builder.Services.AddScoped<PerformanceScoreRepository>();
builder.Services.AddScoped<UserRoleRepository>();
builder.Services.AddScoped<StatusRepository>();
builder.Services.AddScoped<PriorityRepository>();
builder.Services.AddScoped<CompetencyRepository>();
builder.Services.AddScoped<CompetencyLevelRepository>();
builder.Services.AddScoped<EvaluationCategoryRepository>();
builder.Services.AddScoped<NotificationRepository>();
builder.Services.AddScoped<AuditLogRepository>();
builder.Services.AddScoped<TemporaryDataRepository>();
builder.Services.AddScoped<EmployeeCompetencyRepository>();

// Domains (Scoped)
builder.Services.AddScoped<LoginDomain>();
builder.Services.AddScoped<UserDomain>();
builder.Services.AddScoped<OrganizationDomain>();
builder.Services.AddScoped<AuditLogDomain>();
builder.Services.AddScoped<NotificationDomain>();
builder.Services.AddScoped<AdminDashboardDomain>();
builder.Services.AddScoped<EmployeeDashboardDomain>();

// SendGrid
builder.Services.AddSingleton<SendGrid.ISendGridClient>(provider =>
{
    var apiKey = builder.Configuration["SendGrid:ApiKey"];
    return new SendGrid.SendGridClient(apiKey);
});
builder.Services.AddMemoryCache();

// SignalR
builder.Services.AddSignalR();

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Login/";
        options.Cookie.Name = ".PerfInsight.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.HttpContext.Response.Redirect($"/Auth/Login?denied=1&ReturnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}");
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToLogin = context =>
        {
            context.HttpContext.Response.Redirect($"/Auth/Login?required=1&ReturnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}");
            return Task.CompletedTask;
        };
    });

// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("OrgOnly", p => p.RequireRole("Organization"));
    options.AddPolicy("DeptOnly", p => p.RequireRole("Department"));
    options.AddPolicy("EmployeeOnly", p => p.RequireRole("Employee"));
    options.AddPolicy("DevOnly", p => p.RequireRole("Developer"));
});

// Localization
builder.Services.AddLocalization();
builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix);

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("logoPolicy", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});

var app = builder.Build();

// Localization options
var supportedCultures = new[] { new CultureInfo("ar"), new CultureInfo("en") };
var locOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ar"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};
locOptions.RequestCultureProviders.Clear();
locOptions.RequestCultureProviders.Add(new CookieRequestCultureProvider());
locOptions.RequestCultureProviders.Add(new AcceptLanguageHeaderRequestCultureProvider());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRequestLocalization(locOptions);
app.UseRateLimiter();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<NotificationHub>("/notificationHub");

// Seed database on first run
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<PerfInsightContext>();
    context.Database.EnsureCreated();
    if (!context.tblUserRoles.Any())
    {
        DbSeeder.SeedAll(context);
    }
}

app.Run();
