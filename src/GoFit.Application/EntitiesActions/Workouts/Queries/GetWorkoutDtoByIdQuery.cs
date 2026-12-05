using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using MediatR;
using WorkoutDto = GoFit.Application.EntitiesActions.Workouts.Dtos.WorkoutDto;

namespace GoFit.Application.EntitiesActions.Workouts.Queries;

public record GetWorkoutDtoByIdQuery(Guid Id)
    : IRequest<Result<WorkoutDto?>>, IRequireActor
{ }

public class GetWorkoutDtoByIdQueryHandler : IRequestHandler<GetWorkoutDtoByIdQuery, Result<WorkoutDto?>>
{
    private readonly IWorkoutRepository _workoutRepository;
    private readonly ICurrentActor _currentActor;

    public GetWorkoutDtoByIdQueryHandler(IWorkoutRepository workoutRepository, ICurrentActor currentActor)
    {
        _workoutRepository = workoutRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<WorkoutDto?>> Handle(GetWorkoutDtoByIdQuery request, CancellationToken cancellationToken)
    {
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        if (athleteId is null)
            return default;

        Workout? workout = await _workoutRepository.GetWithDetailsAsync(request.Id);

        if (workout is null)
            return default;

        if (workout.WorkoutPlan.AthleteId != athleteId)
            return default;

        return ToDto(workout);
    }

    private static WorkoutDto ToDto(Workout workout)
        => new()
        {
            Id = workout.Id,
            WorkoutPlanId = workout.WorkoutPlanId,
            Name = workout.Name,
            Description = workout.Description,
            Order = workout.Order,
            WorkoutExercises = workout.WorkoutExercises.OrderBy(we => we.Order).Select(we => new WorkoutExerciseDto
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
        };
}
