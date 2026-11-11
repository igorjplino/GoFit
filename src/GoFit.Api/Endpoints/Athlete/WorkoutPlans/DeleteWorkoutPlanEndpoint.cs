using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class DeleteWorkoutPlanEndpoint :
    BaseEndpoint<DeleteWorkoutPlanCommand, Guid?>
{
    public DeleteWorkoutPlanEndpoint(ILogger<DeleteWorkoutPlanEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Delete("workout-plans/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutPlans);
    }

    public override async Task HandleAsync(DeleteWorkoutPlanCommand req, CancellationToken ct)
    {
        req = req with
        {
            WorkoutPlanId = Route<Guid>("id")
        };

        Result<Guid?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
