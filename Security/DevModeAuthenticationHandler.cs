using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace JobTracker.Security;

/// <summary>
/// LOCAL DEV MODE ONLY.
///
/// When Entra ID is not configured (TenantId/ClientId still placeholders),
/// Program.cs registers this handler instead of the real OpenID Connect
/// sign-in. It automatically "signs in" a pretend user who holds all three
/// roles (Admin, Editor, Viewer), so Jeff can test every screen — including
/// Add/Edit/Delete — on his own machine without Azure.
///
/// This handler is never registered once real Entra values are filled in,
/// so it cannot weaken the real sign-in. The yellow banner in the top bar
/// makes dev mode obvious on every page.
/// </summary>
public class DevModeAuthenticationHandler
    : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DevMode";

    public DevModeAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "Jeff (local dev)"),
            new Claim(ClaimTypes.Role, AppRoles.Admin),
            new Claim(ClaimTypes.Role, AppRoles.Editor),
            new Claim(ClaimTypes.Role, AppRoles.Viewer)
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
