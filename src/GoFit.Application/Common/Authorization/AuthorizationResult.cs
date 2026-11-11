namespace GoFit.Application.Common.Authorization;

/// <summary>
/// The outcome of one authorization rule. Deliberately denies by default, so a struct that was never
/// explicitly allowed cannot let a request through.
/// </summary>
public readonly struct AuthorizationResult
{
    private const string DefaultReason = "You are not allowed to perform this action.";

    private readonly bool _isAllowed;
    private readonly string? _reason;

    private AuthorizationResult(bool isAllowed, string? reason)
    {
        _isAllowed = isAllowed;
        _reason = reason;
    }

    public bool IsAllowed => _isAllowed;

    public string Reason => _reason ?? DefaultReason;

    public static AuthorizationResult Allow() => new(true, null);

    public static AuthorizationResult Forbid(string reason) => new(false, reason);
}
