using GoFit.Api.Authorization;
using GoFit.Api.Endpoints.Common.Account.Validators;
using GoFit.Api.Extensions;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Authorization;
using GoFit.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Api.Endpoints.Common.Account;

public class LoginEndpoint :
    BaseEndpoint<LoginRequest, LoggedUserResponse>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAuthorizationService _authorizationService;

    public SignInManager<AppUser> SignInManager { get; set; } = default!;
    public LoginEndpoint(
        ILogger<LoginEndpoint> logger,
        UserManager<AppUser> userManager,
        IAuthorizationService authorizationService)
        : base(logger)
    {
        _userManager = userManager;
        _authorizationService = authorizationService;
    }

    public override void Configure()
    {
        Post("account/login");
        AllowAnonymous();
        Validator<LoginRequestValidator>();
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        if (!AuthCookie.TryGetAppRole(HttpContext.Request, out var appRole))
        {
            AddError($"The {AuthCookie.AppHeader} header must name the app signing in.");
            await Send.ErrorsAsync(400, ct);
            return;
        }

        AppUser? user = await _userManager.FindByEmailAsync(req.Email);

        if (user is null)
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await SignInManager.CheckPasswordSignInAsync(user, req.Password, false);

        if (!result.Succeeded)
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var roles = await _userManager.GetRolesAsync(user);

        // Each app signs the user in as its own role only.
        if (!roles.Contains(appRole))
        {
            AddError("This account cannot sign in to this app.");
            await Send.ErrorsAsync(403, ct);
            return;
        }

        // The session carries only this app's role, so it can never reach the other app's endpoints.
        var accessToken = _authorizationService.GenerateToken(user, [appRole]);

        // The token only travels in this HttpOnly cookie - it is deliberately not part of the response body.
        HttpContext.Response.Cookies.Append(AuthCookie.NameFor(appRole), accessToken.Value, AuthCookie.Options(accessToken.ExpiresAt));

        var loggedUser = new LoggedUserResponse(user.DisplayName, user.Email, appRole, RolePermissions.For(appRole).ToArray());

        await Send.OkAsync(loggedUser, ct);
    }
}

public record LoginRequest(
    string Email,
    string Password)
{ }

public record LoggedUserResponse(
    string DisplayName,
    string? Email,
    string Role,
    string[] Permissions)
{ }
