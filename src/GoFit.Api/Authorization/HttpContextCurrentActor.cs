using System.Security.Claims;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Api.Authorization;

/// <summary>
/// Resolves the caller from the access token's uid claim. Scoped, so the athlete lookup runs at most once
/// per request however many validators and handlers ask for it.
/// </summary>
public class HttpContextCurrentActor : ICurrentActor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IAthleteRepository _athleteRepository;

    private bool _athleteIdResolved;
    private Guid? _athleteId;

    public HttpContextCurrentActor(
        IHttpContextAccessor httpContextAccessor,
        IAthleteRepository athleteRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _athleteRepository = athleteRepository;
    }

    public string? UserId
    {
        get
        {
            var principal = _httpContextAccessor.HttpContext?.User;

            if (principal?.Identity?.IsAuthenticated != true)
            {
                return null;
            }

            var userId = principal.FindFirstValue(GoFitClaimTypes.UserId);
            return string.IsNullOrEmpty(userId) ? null : userId;
        }
    }

    public string RequireUserId()
    {
        return UserId
               ?? throw new InvalidOperationException(
                   "No actor on the current request. A request that needs one must be marked IRequireActor.");
    }

    public async ValueTask<Guid?> GetAthleteIdAsync(CancellationToken ct = default)
    {
        if (_athleteIdResolved)
        {
            return _athleteId;
        }

        var userId = UserId;
        _athleteId = userId is null
            ? null
            : (await _athleteRepository.GetByAppUserIdAsync(userId))?.Id;
        _athleteIdResolved = true;

        return _athleteId;
    }
}
