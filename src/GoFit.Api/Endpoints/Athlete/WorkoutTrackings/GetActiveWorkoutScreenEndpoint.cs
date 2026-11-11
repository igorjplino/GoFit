using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Workouts.Dtos;
using GoFit.Application.EntitiesActions.Workouts.Queries;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public record ActiveWorkoutScreenRequest(Guid Id);

/// <summary>Everything the active-workout page needs: the tracking and the planned workout it follows.</summary>
public record ActiveWorkoutScreenResponse(WorkoutTrackingDto Tracking, WorkoutDto Workout);

/// <summary>
/// Screen endpoint: composes the two existing queries so the page renders from one response. Ownership and
/// every other rule stay in those queries; either one coming back empty answers 404, as does a tracking whose
/// planned workout has been deleted.
/// </summary>
public class GetActiveWorkoutScreenEndpoint :
    BaseEndpoint<ActiveWorkoutScreenRequest, ActiveWorkoutScreenResponse?>
{
    public GetActiveWorkoutScreenEndpoint(ILogger<GetActiveWorkoutScreenEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("workout-trackings/{id}/screen");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutTracking);
    }

    public override async Task HandleAsync(ActiveWorkoutScreenRequest req, CancellationToken ct)
    {
        Result<WorkoutTrackingDto?> trackingResult = await Mediator.Send(new GetWorkoutTrackingByIdQuery(req.Id), ct);

        Result<ActiveWorkoutScreenResponse?> result = await trackingResult.Match(
            async tracking => tracking is null
                ? new Result<ActiveWorkoutScreenResponse?>()
                : await WithWorkoutAsync(tracking, ct),
            error => Task.FromResult<Result<ActiveWorkoutScreenResponse?>>(error));

        await HandleResultResponse(result, ct);
    }

    private async Task<Result<ActiveWorkoutScreenResponse?>> WithWorkoutAsync(
        WorkoutTrackingDto tracking,
        CancellationToken ct)
    {
        if (tracking.WorkoutId is not { } workoutId)
            return new Result<ActiveWorkoutScreenResponse?>();

        Result<WorkoutDto?> workoutResult = await Mediator.Send(new GetWorkoutDtoByIdQuery(workoutId), ct);

        return workoutResult.Match<Result<ActiveWorkoutScreenResponse?>>(
            workout => workout is null ? new Result<ActiveWorkoutScreenResponse?>() : new ActiveWorkoutScreenResponse(tracking, workout),
            error => error);
    }
}
