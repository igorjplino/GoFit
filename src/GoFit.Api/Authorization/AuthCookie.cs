using GoFit.Domain.Authorization;

namespace GoFit.Api.Authorization;

/// <summary>
/// The cookies that carry the JWT, one per app. Cookies are scoped to the host and ignore the port, so the
/// Athlete and Admin apps would otherwise share one session. Each app names itself in the <see cref="AppHeader"/>
/// header and gets its own cookie, so it is signed in only as its own role.
/// Defined once so the login that writes a cookie, the logout that deletes it and the bearer handler that reads it
/// can never disagree: a delete with different attributes (e.g. Path) leaves the browser's cookie in place.
/// </summary>
public static class AuthCookie
{
    public const string AppHeader = "X-GoFit-App";

    /// <summary>Reads the calling app's role from <see cref="AppHeader"/>; false unless it is exactly one of <see cref="AppRoles.All"/>.</summary>
    public static bool TryGetAppRole(HttpRequest request, out string appRole)
    {
        string? value = request.Headers[AppHeader];
        appRole = AppRoles.All.FirstOrDefault(role => role == value) ?? string.Empty;
        return appRole.Length > 0;
    }

    public static string NameFor(string appRole) => "access_token_" + appRole.ToLowerInvariant();

    public static CookieOptions Options(DateTimeOffset? expires = null)
        => new()
        {
            HttpOnly = true,
            // Always Secure: the API and both Angular dev servers already run over https.
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            Expires = expires
        };
}
