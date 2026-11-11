using MediatR;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.EntitiesActions.WorkoutPlans.Dtos;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Commands;

public record CreateWorkoutPlanCommand(
    string Title,
    string? Description,
    IEnumerable<WorkoutDto> Workouts)
    : IRequest<Result<Guid>>, IRequireAthlete
{ }

public class CreateWorkoutPlanCommandHandler : IRequestHandler<CreateWorkoutPlanCommand, Result<Guid>>
{
    private readonly IWorkoutPlanRepository _workoutPlanRepository;
    private readonly ICurrentActor _currentActor;

    public CreateWorkoutPlanCommandHandler(IWorkoutPlanRepository workoutPlanRepository, ICurrentActor currentActor)
    {
        _workoutPlanRepository = workoutPlanRepository;
        _currentActor = currentActor;
    }

    public async Task<Result<Guid>> Handle(CreateWorkoutPlanCommand request, CancellationToken cancellationToken)
    {
        // Non-null because the command is IRequireAthlete: AuthorizationBehaviour has already answered 403
        // if the account has no athlete.
        var athleteId = await _currentActor.GetAthleteIdAsync(cancellationToken);

        var workoutPlan = ToModel(request, athleteId!.Value);

        return await _workoutPlanRepository.CreateAsync(workoutPlan);
    }

    private static WorkoutPlan ToModel(CreateWorkoutPlanCommand request, Guid athleteId)
        => new()
        {
            AthleteId = athleteId,
            Title = request.Title,
            Description = request.Description,
            Workouts = request.Workouts.Select(w => new Workout
            {
                Name = w.Name,
                Description = w.Description,
                Order = w.Order,
                WorkoutExercises = w.WorkoutExercises.Select(we => new WorkoutExercise
                {
                    ExerciseId = we.ExerciseId,
                    Order = we.Order,
                    Sets = we.Sets.Select(ws => new WorkoutSet
                    {
                        WarmUp = ws.WarmUp,
                        UntilFailure = ws.UntilFailure,
                        MinRepetitions = ws.MinRepetitions,
                        MaxRepetitions = ws.MaxRepetitions,
                        ResetTime = ws.ResetTime,
                        Weight = ws.Weight,
                        Order = ws.Order
                    }).ToList()
                }).ToList()
            }).ToList()
        };
}
