using FastEndpoints;
using GoFit.Api.Authorization;
using GoFit.Api.Endpoints.Common.Account.Validators;

namespace GoFit.Api.Endpoints.Common.Account;

public class LogoutEndpoint : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("account/logout");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        HttpContext.Response.Cookies.Delete(AuthCookie.Name, AuthCookie.Options());
        await Send.NoContentAsync();
    }
}
