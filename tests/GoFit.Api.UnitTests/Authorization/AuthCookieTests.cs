using GoFit.Api.Authorization;
using GoFit.Domain.Authorization;
using Microsoft.AspNetCore.Http;

namespace GoFit.Api.UnitTests.Authorization;

public class AuthCookieTests
{
    private static HttpRequest RequestWithApp(string? app)
    {
        var context = new DefaultHttpContext();
        if (app is not null)
        {
            context.Request.Headers[AuthCookie.AppHeader] = app;
        }

        return context.Request;
    }

    [Theory]
    [InlineData(AppRoles.Admin)]
    [InlineData(AppRoles.Athlete)]
    public void TryGetAppRole_KnownRole_ReturnsIt(string app)
    {
        var found = AuthCookie.TryGetAppRole(RequestWithApp(app), out var appRole);

        Assert.True(found);
        Assert.Equal(app, appRole);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("admin")]
    [InlineData("Trainer")]
    public void TryGetAppRole_MissingOrUnknownApp_ReturnsFalse(string? app)
    {
        var found = AuthCookie.TryGetAppRole(RequestWithApp(app), out var appRole);

        Assert.False(found);
        Assert.Equal(string.Empty, appRole);
    }

    [Theory]
    [InlineData(AppRoles.Admin, "access_token_admin")]
    [InlineData(AppRoles.Athlete, "access_token_athlete")]
    public void NameFor_GivesOneCookiePerApp(string appRole, string expected)
    {
        Assert.Equal(expected, AuthCookie.NameFor(appRole));
    }
}
