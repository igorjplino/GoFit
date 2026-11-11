using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.Workouts;

public class DeleteWorkoutEndpoint :
    BaseEndpoint<DeleteWorkoutCommand, Guid?>
{
    public DeleteWorkoutEndpoint(ILogger<DeleteWorkoutEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Delete("workouts/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkouts);
    }

    public override async Task HandleAsync(DeleteWorkoutCommand req, CancellationToken ct)
    {
        req = req with
        {
            WorkoutId = Route<Guid>("id")
        };

        Result<Guid?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
