namespace GoFit.Application.Common.Authorization;

/// <summary>
/// Marks a request that acts on behalf of the calling user. AuthorizationBehaviour rejects it with
/// UnauthenticatedException when the caller cannot be resolved, so a handler never sees a missing actor.
/// </summary>
/// <remarks>
/// Never put this on a request that is also sent outside an HTTP request (startup seeding, Hangfire) - there
/// is no actor there. CreateAthleteCommand is the standing example: it takes a target AppUserId instead.
/// </remarks>
public interface IRequireActor;
