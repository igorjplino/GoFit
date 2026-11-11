using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class CreateWorkoutPlanEndpoint :
    BaseEndpoint<CreateWorkoutPlanCommand, Guid>
{
    public CreateWorkoutPlanEndpoint(ILogger<CreateWorkoutPlanEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Post("workout-plans");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.CreateWorkoutPlans);
    }

    public override async Task HandleAsync(CreateWorkoutPlanCommand req, CancellationToken ct)
    {
        Result<Guid> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
