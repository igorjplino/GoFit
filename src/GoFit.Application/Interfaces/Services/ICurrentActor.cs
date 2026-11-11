namespace GoFit.Application.Interfaces.Services;

/// <summary>
/// Who is making the current request. Resolved by the Api layer from the access token.
/// </summary>
/// <remarks>
/// Only meaningful inside an HTTP request. Outside one (startup seeding, Hangfire jobs) there is no actor,
/// so a request sent from there must not be marked IRequireActor.
/// </remarks>
public interface ICurrentActor
{
    /// <summary>The caller's AppUser id, or null when the request is unauthenticated.</summary>
    string? UserId { get; }

    /// <summary>
    /// The caller's AppUser id. Throws when there is none: AuthorizationBehaviour has already rejected an
    /// IRequireActor request without an actor, so reaching this without one is a programming error.
    /// </summary>
    string RequireUserId();

    /// <summary>The Athlete linked to the caller, or null when the account has none.</summary>
    ValueTask<Guid?> GetAthleteIdAsync(CancellationToken ct = default);
}
