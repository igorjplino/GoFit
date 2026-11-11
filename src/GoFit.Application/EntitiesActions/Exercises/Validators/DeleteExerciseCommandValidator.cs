using FluentValidation;
using GoFit.Application.Common.Validators;
using GoFit.Application.EntitiesActions.Exercises.Commands;
using GoFit.Application.Interfaces;
using GoFit.Domain.Entities;

namespace GoFit.Application.EntitiesActions.Exercises.Validators;

public class DeleteExerciseCommandValidator : AbstractValidator<DeleteExerciseCommand>
{
    private readonly IExerciseRepository _exerciseRepository;

    public DeleteExerciseCommandValidator(IExerciseRepository exerciseRepository)
    {
        _exerciseRepository = exerciseRepository;

        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.ExerciseId)
            .SetValidator(new EntityMustExistsValidator<Exercise>(exerciseRepository))
            .MustAsync(IsNotUsedInWorkouts)
            .WithMessage("This exercise is used in athletes' workouts and can't be deleted.");
    }

    private async Task<bool> IsNotUsedInWorkouts(Guid exerciseId, CancellationToken ct)
        => !await _exerciseRepository.IsUsedInWorkoutsAsync(exerciseId);
}
