using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class FinishWorkoutTrackingEndpoint :
    BaseEndpoint<FinishWorkoutTrackingCommand, Guid>
{
    public FinishWorkoutTrackingEndpoint(ILogger<FinishWorkoutTrackingEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workout-trackings/{WorkoutsTrackingId}/finish");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutTracking);
    }

    public override async Task HandleAsync(FinishWorkoutTrackingCommand req, CancellationToken ct)
    {
        Result<Guid> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
