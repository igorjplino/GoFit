using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class GetMyWorkoutHistoryEndpoint :
    BaseEndpointWithoutRequest<List<WorkoutTrackingSummaryDto>>
{
    public GetMyWorkoutHistoryEndpoint(ILogger<GetMyWorkoutHistoryEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("workout-trackings/history");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutTracking);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result<List<WorkoutTrackingSummaryDto>> result = await Mediator.Send(new ListWorkoutTrackingHistoryByAthleteQuery(), ct);

        await HandleResultResponse(result, ct);
    }
}
