using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class GetWorkoutTrackingIdEndpoint :
    BaseEndpoint<GetWorkoutTrackingByIdQuery, WorkoutTrackingDto?>
{
    public GetWorkoutTrackingIdEndpoint(ILogger<GetWorkoutTrackingIdEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("workout-trackings/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutTracking);
    }

    public override async Task HandleAsync(GetWorkoutTrackingByIdQuery req, CancellationToken ct)
    {
        Result<WorkoutTrackingDto?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
