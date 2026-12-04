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
        // Signs out of the calling app only; the other app's session stays.
        if (AuthCookie.TryGetAppRole(HttpContext.Request, out var appRole))
        {
            HttpContext.Response.Cookies.Delete(AuthCookie.NameFor(appRole), AuthCookie.Options());
        }


        await Send.NoContentAsync();
    }
}
