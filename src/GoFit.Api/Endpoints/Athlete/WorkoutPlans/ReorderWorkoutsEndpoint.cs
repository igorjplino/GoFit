using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class ReorderWorkoutsEndpoint :
    BaseEndpoint<ReorderWorkoutsCommand, Guid?>
{
    public ReorderWorkoutsEndpoint(ILogger<ReorderWorkoutsEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("workout-plans/{id}/workout-order");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.EditWorkoutPlans);
    }

    public override async Task HandleAsync(ReorderWorkoutsCommand req, CancellationToken ct)
    {
        req = req with
        {
            WorkoutPlanId = Route<Guid>("id")
        };

        Result<Guid?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
