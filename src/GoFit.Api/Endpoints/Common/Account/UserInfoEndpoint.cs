using FastEndpoints;
using GoFit.Api.Authorization;
using GoFit.Api.Endpoints.Common.Account.Validators;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Authorization;
using GoFit.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Api.Endpoints.Common.Account;

public class UserInfoEndpoint :
    EndpointWithoutRequest<LoggedUserResponse>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ICurrentActor _currentActor;

    public UserInfoEndpoint(UserManager<AppUser> userManager, ICurrentActor currentActor)
    {
        _userManager = userManager;
        _currentActor = currentActor;
    }

    public override void Configure()
    {
        // Anonymous on purpose: the SPA calls this from its APP_INITIALIZER before anyone has signed in,
        // and needs 204 rather than 401 to decide there is no session.
        AllowAnonymous();
        Get("account/user-info");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var appUserId = _currentActor.UserId;

        if (appUserId is null)
        {
            await Send.NoContentAsync(ct);
            return;
        }

        AppUser? user = await _userManager.FindByIdAsync(appUserId);

        // A valid token whose user row has been deleted.
        if (user is null)
        {
            await Send.NoContentAsync(ct);
            return;
        }

        // The session belongs to the calling app; no app, or a user who no longer has its role, means no session.
        if (!AuthCookie.TryGetAppRole(HttpContext.Request, out var appRole)
            || !(await _userManager.GetRolesAsync(user)).Contains(appRole))
        {
            await Send.NoContentAsync(ct);
            return;
        }

        var loggedUser = new LoggedUserResponse(user.DisplayName, user.Email, appRole, RolePermissions.For(appRole).ToArray());

        await Send.OkAsync(loggedUser, ct);
    }
}
