using FastEndpoints;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete;

/// <summary>
/// The Athlete app's API: routes under /api/athlete, reachable only by the Athlete role. Endpoints still
/// declare their own permissions; the role check is the audience boundary on top of them.
/// </summary>
public sealed class AthleteGroup : Group
{
    public AthleteGroup()
    {
        Configure("athlete", ep => ep.Roles(AppRoles.Athlete));
    }
}
