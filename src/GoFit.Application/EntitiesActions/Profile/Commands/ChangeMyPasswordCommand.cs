using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces.Services;
using GoFit.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace GoFit.Application.EntitiesActions.Profile.Commands;

public record ChangeMyPasswordCommand(string CurrentPassword, string NewPassword)
    : IRequest<Result<bool>>, IRequireActor
{ }

public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, Result<bool>>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ICurrentActor _currentActor;

    public ChangeMyPasswordCommandHandler(UserManager<AppUser> userManager, ICurrentActor currentActor)
    {
        _userManager = userManager;
        _currentActor = currentActor;
    }

    public async Task<Result<bool>> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
    {
        var appUserId = _currentActor.RequireUserId();

        AppUser? user = await _userManager.FindByIdAsync(appUserId);

        if (user is null)
        {
            return new InvalidOperationException("User not found.");
        }

        IdentityResult identityResult = await _userManager.ChangePasswordAsync(
            user, request.CurrentPassword, request.NewPassword);

        if (!identityResult.Succeeded)
        {
            return new InvalidOperationException(
                string.Join(" ", identityResult.Errors.Select(error => error.Description)));
        }

        return true;
    }
}
