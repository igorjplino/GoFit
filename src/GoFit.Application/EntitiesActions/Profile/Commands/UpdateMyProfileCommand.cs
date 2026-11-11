using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.Profile.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Application.EntitiesActions.Profile.Commands;

public record UpdateMyProfileCommand(string Name) : IRequest<Result<ProfileDto>>, IRequireActor
{ }

public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, Result<ProfileDto>>
{
    private readonly IAthleteRepository _athleteRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly ICurrentActor _currentActor;

    public UpdateMyProfileCommandHandler(
        IAthleteRepository athleteRepository,
        UserManager<AppUser> userManager,
        ICurrentActor currentActor)
    {
        _athleteRepository = athleteRepository;
        _userManager = userManager;
        _currentActor = currentActor;
    }

    public async Task<Result<ProfileDto>> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var appUserId = _currentActor.RequireUserId();

        AppUser? user = await _userManager.FindByIdAsync(appUserId);

        if (user is null)
        {
            return default;
        }

        var name = request.Name.Trim();

        // The name is stored in GoFitDb (Athlete) and IdentityDb (AppUser). They are separate
        // databases with no shared transaction, so the athlete row is written first: its Name column
        // carries the stricter constraints, and the read path sources the name from AppUser. If the
        // identity write below fails, nothing the user can see has changed and a retry reconciles both.
        var athlete = await _athleteRepository.GetByAppUserIdAsync(appUserId);

        if (athlete is not null)
        {
            // Load-then-mutate: the context is NoTracking and UpdateAsync writes every column,
            // so a freshly constructed entity would wipe AppUserId, Email and Type.
            athlete.Name = name;
            athlete.DisplayName = name;

            await _athleteRepository.UpdateAsync(athlete);
        }

        user.DisplayName = name;
        IdentityResult identityResult = await _userManager.UpdateAsync(user);

        if (!identityResult.Succeeded)
        {
            return new InvalidOperationException(
                string.Join(" ", identityResult.Errors.Select(error => error.Description)));
        }

        return new ProfileDto
        {
            Name = name,
            Email = user.Email ?? string.Empty
        };
    }
}
