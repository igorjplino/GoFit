using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class UpdateWorkoutPlanEndpoint :
    BaseEndpoint<UpdateWorkoutPlanCommand, Guid?>
{
    public UpdateWorkoutPlanEndpoint(ILogger<UpdateWorkoutPlanEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workout-plans/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutPlans);
    }

    public override async Task HandleAsync(UpdateWorkoutPlanCommand req, CancellationToken ct)
    {
        req = req with
        {
            WorkoutPlanId = Route<Guid>("id")
        };

        Result<Guid?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
