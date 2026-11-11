using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.Profile.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Application.EntitiesActions.Profile.Queries;

public record GetMyProfileQuery : IRequest<Result<ProfileDto>>, IRequireActor
{ }

public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, Result<ProfileDto>>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ICurrentActor _currentActor;

    public GetMyProfileQueryHandler(UserManager<AppUser> userManager, ICurrentActor currentActor)
    {
        _userManager = userManager;
        _currentActor = currentActor;
    }

    public async Task<Result<ProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        var appUserId = _currentActor.RequireUserId();

        AppUser? user = await _userManager.FindByIdAsync(appUserId);

        if (user is null)
        {
            return default;
        }

        // The name is read from the identity user because that is the copy the header greeting
        // and Account/User-Info already show, and an Athlete row may not exist (e.g. admins).
        return new ProfileDto
        {
            Name = user.DisplayName,
            Email = user.Email ?? string.Empty
        };
    }
}
