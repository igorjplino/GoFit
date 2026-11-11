using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.Workouts;

public class UpdateWorkoutEndpoint :
    BaseEndpoint<UpdateWorkoutCommand, Guid?>
{
    public UpdateWorkoutEndpoint(ILogger<UpdateWorkoutEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workouts/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkouts);
    }

    public override async Task HandleAsync(UpdateWorkoutCommand req, CancellationToken ct)
    {
        req = req with
        {
            WorkoutId = Route<Guid>("id")
        };

        Result<Guid?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
