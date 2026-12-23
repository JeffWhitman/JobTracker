using JobTracker.Data;
using JobTracker.Repositories;
using JobTracker.Security;
using JobTracker.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Microsoft Entra ID (OpenID Connect) + role-based authorization.
//
// If AzureAd:TenantId and AzureAd:ClientId are still bracketed placeholders,
// the app runs in LOCAL DEV MODE: a pretend user with all three roles
// (Admin/Editor/Viewer) is signed in automatically by
// DevModeAuthenticationHandler, so every screen can be tested locally.
//
// Once real TenantId/ClientId values are filled in (via User Secrets in
// development, appsettings.Production.json on IIS), Entra sign-in turns on,
// every page requires a signed-in user, and the Entra App Roles
// (Admin / Editor / Viewer, see Security/AppRoles.cs and README.md)
// decide who may add, edit, or delete. Viewing requires sign-in.
// ---------------------------------------------------------------------------
var tenantId = builder.Configuration["AzureAd:TenantId"];
var clientId = builder.Configuration["AzureAd:ClientId"];

static bool IsConfigured(string? value) =>
    !string.IsNullOrWhiteSpace(value) &&
    !value.Contains('[') && !value.Contains(']') &&
    Guid.TryParse(value, out _);

var entraEnabled = IsConfigured(tenantId) && IsConfigured(clientId);

// The layout reads this flag to show either the sign-in state or the
// "local dev mode" banner.
builder.Configuration["JobTracker:EntraEnabled"] = entraEnabled.ToString();

if (entraEnabled)
{
    builder.Services
        .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

    // Signed in but lacking the required role -> friendly Access Denied
    // page instead of a raw 403.
    builder.Services.Configure<CookieAuthenticationOptions>(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options => options.AccessDeniedPath = "/Home/AccessDenied");
}
else
{
    // Local dev mode: automatic pretend Admin (see the handler's comments).
    // This branch is never taken once Entra is configured.
    builder.Services
        .AddAuthentication(DevModeAuthenticationHandler.SchemeName)
        .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,
            DevModeAuthenticationHandler>(
            DevModeAuthenticationHandler.SchemeName, _ => { });
}

builder.Services.AddAuthorization(options =>
{
    // Require a signed-in user for everything, unless a page explicitly
    // allows anonymous access. Role checks ([Authorize(Roles = ...)] on
    // the controllers) layer on top of this.
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// ---------------------------------------------------------------------------
// Database + layers: Controllers -> Services -> Repositories -> DbContext
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<JobTrackerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("JobTrackerDb")));

builder.Services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IInterviewRepository, InterviewRepository>();
builder.Services.AddScoped<IInterviewService, InterviewService>();

builder.Services.AddControllersWithViews()
    // Provides /MicrosoftIdentity/Account/SignIn and SignOut endpoints.
    .AddMicrosoftIdentityUI();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Sign-in/sign-out endpoints from Microsoft.Identity.Web.UI.
app.MapControllers();

app.Run();
