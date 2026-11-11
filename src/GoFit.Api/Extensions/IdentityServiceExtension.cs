using FastEndpoints.Security;
using GoFit.Api.Authorization;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities.Identity;
using GoFit.Infrastructure.Contexts.IdentityDb;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Api.Extensions;

public static class IdentityServiceExtension
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddAuthenticationJwtBearer(
        signingOptions =>
        {
            signingOptions.SigningKey = config["Token:Key"];
        },
        options =>
        {
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = ctx =>
                {
                    if (ctx.Request.Cookies.ContainsKey(AuthCookie.Name))
                    {
                        ctx.Token = ctx.Request.Cookies[AuthCookie.Name];
                    }
                        
                    return Task.CompletedTask;
                }
            };
        });
        
        services.AddDefaultIdentity<AppUser>(opt =>
        {
            // Users sign in by email (UserName mirrors it), so it must be unique and well-formed.
            opt.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<AppIdentityDbContext>()
        .AddSignInManager();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentActor, HttpContextCurrentActor>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);
        services.AddAuthorization();
        services.AddTransient<IClaimsTransformation, PermissionClaimsTransformation>();

        return services;
    }
}
