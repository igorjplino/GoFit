using GoFit.Application.Common;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;
using GoFit.Domain.Enums;
using MediatR;

namespace GoFit.Application.EntitiesActions.Exercises.Commands;
public record UpdateExerciseCommand(
    Guid ExerciseId,
    string Name,
    string? Description,
    MuscleGroup PrimaryMuscleGroup = default,
    ExerciseCategory Category = default,
    IReadOnlyList<MuscleGroup>? SecondaryMuscleGroups = null,
    IReadOnlyList<string>? Instructions = null,
    IReadOnlyList<string>? Tips = null)
    : IRequest<Result<UpdateExerciseCommand>>, IExerciseDetails
{ }

public class UpdateExerciseCommandHandler : IRequestHandler<UpdateExerciseCommand, Result<UpdateExerciseCommand>>
{
    private readonly IExerciseRepository _exerciseRepository;

    public UpdateExerciseCommandHandler(IExerciseRepository exerciseRepository)
    {
        _exerciseRepository = exerciseRepository;
    }

    public async Task<Result<UpdateExerciseCommand>> Handle(UpdateExerciseCommand request, CancellationToken cancellationToken)
    {
        var exercise = new Exercise
        {
            Id = request.ExerciseId,
            Name = request.Name,
            Description = request.Description,
            PrimaryMuscleGroup = request.PrimaryMuscleGroup,
            Category = request.Category,
            SecondaryMuscleGroups = request.SecondaryMuscleGroups?.ToList() ?? [],
            Instructions = request.Instructions?.ToList() ?? [],
            Tips = request.Tips?.ToList() ?? []
        };

        await _exerciseRepository.UpdateAsync(exercise);

        return request;
    }
}
