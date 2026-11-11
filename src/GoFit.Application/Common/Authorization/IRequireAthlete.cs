namespace GoFit.Application.Common.Authorization;

/// <summary>
/// A request that needs the caller to have an Athlete linked to their account, not just to be signed in.
/// Missing athlete is a 403, not a 400: the account is valid, it just may not do this.
/// </summary>
public interface IRequireAthlete : IRequireActor;
