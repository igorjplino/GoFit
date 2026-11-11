using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class GetMyActiveWorkoutTrackingEndpoint :
    BaseEndpointWithoutRequest<WorkoutTrackingDto?>
{
    public GetMyActiveWorkoutTrackingEndpoint(ILogger<GetMyActiveWorkoutTrackingEndpoint> logger)
        : base(logger)
    {
    }

    protected override bool NullResultIsNotFound => false;

    public override void Configure()
    {
        Get("workout-trackings/active");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutTracking);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result<WorkoutTrackingDto?> result = await Mediator.Send(new GetActiveWorkoutTrackingByAthleteQuery(), ct);

        await HandleResultResponse(result, ct);
    }
}
