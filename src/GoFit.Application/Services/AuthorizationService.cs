using System.Security.Claims;
using FastEndpoints.Security;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities.Identity;
using Microsoft.Extensions.Configuration;

namespace GoFit.Application.Services;

public class AuthorizationService : IAuthorizationService
{
    // There is no refresh token, so the lifetime is how long a login lasts before the user has to sign in again.
    private const int DefaultLifetimeHours = 168;

    private readonly string _key;
    private readonly int _lifetimeHours;

    public AuthorizationService(IConfiguration configuration)
    {
        _key = configuration["Token:Key"]!;
        _lifetimeHours = int.TryParse(configuration["Token:LifetimeHours"], out var hours) && hours > 0
            ? hours
            : DefaultLifetimeHours;
    }

    public GeneratedToken GenerateToken(AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            // new Claim(ClaimTypes.Name, username), // Represents the user's name
            new(ClaimTypes.Email, user.Email!),  // The user's email
            // The id ICurrentActor identifies the caller by.
            new(GoFitClaimTypes.UserId, user.Id),
            // new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Unique token ID
        };

        // var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));

        // var token = new JwtSecurityToken(
        //     claims: claims,
        //     expires: DateTime.UtcNow.AddMinutes(15),
        //     signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        //
        // return new JwtSecurityTokenHandler().WriteToken(token);

        var expiresAt = DateTime.UtcNow.AddHours(_lifetimeHours);

        var token = JwtBearer.CreateToken(
            o =>
            {
                o.SigningKey = _key;
                o.ExpireAt = expiresAt;
                o.User.Roles.Add(roles.ToArray());
                o.User.Claims.AddRange(claims);
                // o.User["UserId"] = "001"; //indexer based claim setting
            });

        return new GeneratedToken(token, expiresAt);
    }
}
