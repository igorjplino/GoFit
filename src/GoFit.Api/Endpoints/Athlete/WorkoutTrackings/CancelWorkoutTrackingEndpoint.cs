using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class CancelWorkoutTrackingEndpoint :
    BaseEndpoint<CancelWorkoutTrackingCommand, Guid>
{
    public CancelWorkoutTrackingEndpoint(ILogger<CancelWorkoutTrackingEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workout-trackings/{WorkoutsTrackingId}/cancel");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutTracking);
    }

    public override async Task HandleAsync(CancelWorkoutTrackingCommand req, CancellationToken ct)
    {
        Result<Guid> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
