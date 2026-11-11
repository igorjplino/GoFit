using FastEndpoints;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Admin;

/// <summary>
/// The Admin app's API: routes under /api/admin, reachable only by the Admin role. Endpoints still
/// declare their own permissions; the role check is the audience boundary on top of them.
/// </summary>
public sealed class AdminGroup : Group
{
    public AdminGroup()
    {
        Configure("admin", ep => ep.Roles(AppRoles.Admin));
    }
}
