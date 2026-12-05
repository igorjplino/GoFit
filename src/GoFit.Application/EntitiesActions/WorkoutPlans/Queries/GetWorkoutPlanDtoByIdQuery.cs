using MediatR;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Queries;

public record GetWorkoutPlanDtoByIdQuery(Guid Id)
    : IRequest<Result<WorkoutPlanDto?>>, IRequireActor
{ }

public class GetWorkoutPlanDtoByIdQueryHandler : IRequestHandler<GetWorkoutPlanDtoByIdQuery, Result<WorkoutPlanDto?>>
{
    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public GetWorkoutPlanDtoByIdQueryHandler(IWorkoutPlanRepository workoutPlanRepository, ICurrentActor currentActor)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<WorkoutPlanDto?>> Handle(GetWorkoutPlanDtoByIdQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        WorkoutPlan? workoutPlan = await _workoutPlanRepository.GetPlanWithDetailsAsync(request.Id);

        if (workoutPlan is null)
            return default;

        if (workoutPlan.AthleteId != athleteId)
            return default;

        return ToDto(workoutPlan);
    }

    private static WorkoutPlanDto ToDto(WorkoutPlan workoutPlan)
        => new()
        {
            Id = workoutPlan.Id,
            Title = workoutPlan.Title,
            Description= workoutPlan.Description,
            Workouts = workoutPlan.Workouts.OrderBy(w => w.Order).Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name,
                Description = w.Description,
                Order = w.Order,
                WorkoutExercises = w.WorkoutExercises.OrderBy(we => we.Order).Select(we => new WorkoutExerciseDto
                {
                    ExerciseId = we.ExerciseId,
                    ExerciseName = we.Exercise?.Name,
                    Order = we.Order,
                    Sets = we.Sets.OrderBy(ws => ws.Order).Select(ws => new WorkoutExerciseSetDto
                    {
                        WarmUp = ws.WarmUp,
                        UntilFailure = ws.UntilFailure,
                        MinRepetitions = ws.MinRepetitions,
                        MaxRepetitions = ws.MaxRepetitions,
                        ResetTime = ws.ResetTime,
                        Weight = ws.Weight,
                        Order = ws.Order
                    })
                })
            })
        };
}
