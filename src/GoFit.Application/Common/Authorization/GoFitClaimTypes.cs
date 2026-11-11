namespace GoFit.Application.Common.Authorization;

/// <summary>
/// Claim types this application issues itself. Kept in the core because the token is generated here
/// (AuthorizationService) and read in the Api (HttpContextCurrentActor) - a literal in two places would
/// drift silently and log everyone out.
/// </summary>
public static class GoFitClaimTypes
{
    /// <summary>The AppUser's identity id. Short name to keep the cookie small.</summary>
    public const string UserId = "uid";
}
