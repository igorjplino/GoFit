using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;

/// <summary>
/// An athlete may only change their own workout tracking. Generic over the command so one rule covers every
/// tracking command (log, edit, remove, finish, cancel), and a new one is covered the day it is written.
/// </summary>
public class WorkoutTrackingOwnershipAuthorizer<TCommand> : IRequestAuthorizer<TCommand>
    where TCommand : IWorkoutTrackingCommand
{
    private readonly IWorkoutTrackingRepository _workoutTrackingRepository;
    private readonly ICurrentActor _currentActor;

    public WorkoutTrackingOwnershipAuthorizer(
        IWorkoutTrackingRepository workoutTrackingRepository,
        ICurrentActor currentActor)
    {
        _workoutTrackingRepository = workoutTrackingRepository;
        _currentActor = currentActor;
    }

    public async Task<AuthorizationResult> AuthorizeAsync(TCommand request, CancellationToken ct)
    {
        var tracking = await _workoutTrackingRepository.GetAsync(request.WorkoutsTrackingId);

        // A tracking that does not exist is not an authorization decision. Allow, and let the validator
        // answer "Workout tracking not found." - forbidding here would tell the caller the id is real.
        if (tracking is null)
        {
            return AuthorizationResult.Allow();
        }

        // Non-null: IWorkoutTrackingCommand is IRequireAthlete, so an account with no athlete was already
        // answered 403 by the behaviour before any authorizer ran.
        var athleteId = await _currentActor.GetAthleteIdAsync(ct);

        return tracking.AthleteId == athleteId
            ? AuthorizationResult.Allow()
            : AuthorizationResult.Forbid("You do not have permission to modify this workout tracking.");
    }
}
