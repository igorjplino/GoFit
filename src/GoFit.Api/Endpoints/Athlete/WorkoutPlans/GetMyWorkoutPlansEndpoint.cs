using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.EntitiesActions.WorkoutPlans.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Athlete.WorkoutPlans;

public class GetMyWorkoutPlansEndpoint :
    BaseEndpointWithoutRequest<List<WorkoutPlanDto>>
{
    public GetMyWorkoutPlansEndpoint(ILogger<GetMyWorkoutPlansEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("workout-plans");
        Group<AthleteGroup>();
        Permissions(AppPermissions.Training.ViewWorkoutPlans);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result<List<WorkoutPlanDto>> result = await Mediator.Send(new ListWorkoutPlansByIAthletedQuery(), ct);

        await HandleResultResponse(result, ct);
    }
}
