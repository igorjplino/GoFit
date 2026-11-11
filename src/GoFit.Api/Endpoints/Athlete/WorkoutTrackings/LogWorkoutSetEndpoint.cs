using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class LogWorkoutSetEndpoint :
    BaseEndpoint<LogWorkoutSetCommand, WorkoutTrackingDto>
{
    public LogWorkoutSetEndpoint(ILogger<LogWorkoutSetEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Post("workout-trackings/{WorkoutsTrackingId}/sets");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutTracking);
    }

    public override async Task HandleAsync(LogWorkoutSetCommand req, CancellationToken ct)
    {
        Result<WorkoutTrackingDto> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
