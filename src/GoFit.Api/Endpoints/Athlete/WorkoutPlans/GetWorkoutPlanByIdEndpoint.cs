using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.EntitiesActions.WorkoutPlans.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class GetWorkoutPlanByIdEndpoint :
    BaseEndpoint<GetWorkoutPlanDtoByIdQuery, WorkoutPlanDto?>
{
    public GetWorkoutPlanByIdEndpoint(ILogger<GetWorkoutPlanByIdEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("workout-plans/{id}");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutPlans);
    }

    public override async Task HandleAsync(GetWorkoutPlanDtoByIdQuery req, CancellationToken ct)
    {
        Result<WorkoutPlanDto?> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
