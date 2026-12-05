using GoFit.Application.Common;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Domain.Enums;
using MediatR;

namespace GoFit.Application.EntitiesActions.Exercises.Commands;

public record CreateExerciseCommand(
    string Name,
    string? Description = null,
    MuscleGroup PrimaryMuscleGroup = default,
    ExerciseCategory Category = default,
    IReadOnlyList<MuscleGroup>? SecondaryMuscleGroups = null,
    IReadOnlyList<string>? Instructions = null,
    IReadOnlyList<string>? Tips = null)
    : IRequest<Result<Guid>>, IExerciseDetails
{ }

public class CreateExerciseCommandhandler : IRequestHandler<CreateExerciseCommand, Result<Guid>>
{
    private readonly IExerciseRepository _exerciseRepository;

    public CreateExerciseCommandhandler(IExerciseRepository exerciseRepository)
    {
        _exerciseRepository = exerciseRepository;
    }

    public async Task<Result<Guid>> Handle(CreateExerciseCommand request, CancellationToken cancellationToken)
    {
        var exercise = new Exercise
        {
            Name = request.Name,
            Description = request.Description,
            PrimaryMuscleGroup = request.PrimaryMuscleGroup,
            Category = request.Category,
            SecondaryMuscleGroups = request.SecondaryMuscleGroups?.ToList() ?? [],
            Instructions = request.Instructions?.ToList() ?? [],
            Tips = request.Tips?.ToList() ?? []
        };

        return await _exerciseRepository.CreateAsync(exercise);
    }
}
