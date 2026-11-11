using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class StartWorkoutTrackingEndpoint :
    BaseEndpoint<StartWorkoutTrackingCommand, Guid>
{
    public StartWorkoutTrackingEndpoint(ILogger<StartWorkoutTrackingEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Post("workout-trackings");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.StartWorkoutTracking);
    }

    public override async Task HandleAsync(StartWorkoutTrackingCommand req, CancellationToken ct)
    {
        Result<Guid> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
