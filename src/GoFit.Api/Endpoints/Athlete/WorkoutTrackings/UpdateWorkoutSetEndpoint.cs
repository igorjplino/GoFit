using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Dtos;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutTrackings;

public class UpdateWorkoutSetEndpoint :
    BaseEndpoint<UpdateWorkoutSetCommand, WorkoutTrackingDto>
{
    public UpdateWorkoutSetEndpoint(ILogger<UpdateWorkoutSetEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workout-trackings/{WorkoutsTrackingId}/sets/{Order}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutTracking);
    }

    public override async Task HandleAsync(UpdateWorkoutSetCommand req, CancellationToken ct)
    {
        Result<WorkoutTrackingDto> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
