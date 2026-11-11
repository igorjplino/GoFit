namespace GoFit.Application.Common.Authorization;

/// <summary>
/// A resource-level authorization rule for one request type - "may this caller touch this row", as opposed to
/// "is this request well formed", which stays with FluentValidation. Same shape as IValidator&lt;T&gt; on purpose:
/// AuthorizationBehaviour resolves every registered authorizer for the request and the first Forbid wins.
/// </summary>
/// <remarks>
/// A rule that cannot decide because the resource does not exist should Allow, leaving the validator to report
/// "not found" - otherwise a bogus id answers 403 and tells the caller the id is real.
/// </remarks>
public interface IRequestAuthorizer<in TRequest>
{
    Task<AuthorizationResult> AuthorizeAsync(TRequest request, CancellationToken ct);
}
