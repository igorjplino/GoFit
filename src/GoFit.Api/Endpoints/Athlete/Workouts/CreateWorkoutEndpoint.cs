using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Workouts.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.Workouts;

public class CreateWorkoutEndpoint :
    BaseEndpoint<CreateWorkoutCommand, Guid>
{
    public CreateWorkoutEndpoint(ILogger<CreateWorkoutEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Post("workouts");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.CreateWorkouts);
    }

    public override async Task HandleAsync(CreateWorkoutCommand req, CancellationToken ct)
    {
        Result<Guid> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
