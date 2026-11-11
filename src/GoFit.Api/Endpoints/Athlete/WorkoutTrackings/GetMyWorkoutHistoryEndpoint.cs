using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class GetMyWorkoutHistoryEndpoint :
    BaseEndpoint<ListWorkoutTrackingHistoryByAthleteQuery, WorkoutHistoryPageDto>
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

    public override async Task HandleAsync(ListWorkoutTrackingHistoryByAthleteQuery req, CancellationToken ct)
    {
        Result<WorkoutHistoryPageDto> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
