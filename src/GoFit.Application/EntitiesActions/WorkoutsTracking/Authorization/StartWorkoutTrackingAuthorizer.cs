using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;

/// <summary>
/// An athlete may only start a workout that belongs to one of their own plans.
/// </summary>
public class StartWorkoutTrackingAuthorizer : IRequestAuthorizer<StartWorkoutTrackingCommand>
{
    private readonly IWorkoutRepository _workoutRepository;
    private readonly ICurrentActor _currentActor;

    public StartWorkoutTrackingAuthorizer(IWorkoutRepository workoutRepository, ICurrentActor currentActor)
    {
        _workoutRepository = workoutRepository;
        _currentActor = currentActor;
    }

    public async Task<AuthorizationResult> AuthorizeAsync(StartWorkoutTrackingCommand request, CancellationToken ct)
    {
        var workout = await _workoutRepository.GetWithDetailsAsync(request.WorkoutId);

        // A workout that does not exist is for EntityMustExistsValidator to report, not a 403.
        if (workout is null)
        {
            return AuthorizationResult.Allow();
        }

        var athleteId = await _currentActor.GetAthleteIdAsync(ct);

        return workout.WorkoutPlan.AthleteId == athleteId
            ? AuthorizationResult.Allow()
            : AuthorizationResult.Forbid("You do not have permission to start this workout.");
    }
}
