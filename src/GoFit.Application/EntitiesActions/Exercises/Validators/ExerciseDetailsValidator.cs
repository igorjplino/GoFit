using FluentValidation;
using GoFit.Application.EntitiesActions.Exercises.Commands;

namespace GoFit.Application.EntitiesActions.Exercises.Validators;

/// <summary>Rules shared by create and update, pulled in with <c>Include</c>.</summary>
public class ExerciseDetailsValidator : AbstractValidator<IExerciseDetails>
{
    public const int MaxInstructions = 10;
    public const int MaxTips = 10;

    public ExerciseDetailsValidator()
    {
        RuleFor(x => x.PrimaryMuscleGroup)
            .IsInEnum()
            .WithMessage("Choose a valid primary muscle group");

        RuleFor(x => x.Category)
            .IsInEnum()
            .WithMessage("Choose a valid category");

        When(x => x.SecondaryMuscleGroups is not null, () =>
        {
            RuleForEach(x => x.SecondaryMuscleGroups)
                .IsInEnum()
                .WithMessage("Secondary muscle groups contain an invalid value");

            RuleFor(x => x.SecondaryMuscleGroups)
                .Must(groups => groups!.Distinct().Count() == groups!.Count)
                .WithMessage("Secondary muscle groups must not repeat");

            RuleFor(x => x.SecondaryMuscleGroups)
                .Must((command, groups) => !groups!.Contains(command.PrimaryMuscleGroup))
                .WithMessage("The primary muscle group can't also be a secondary one");
        });

        When(x => x.Instructions is not null, () =>
        {
            RuleFor(x => x.Instructions!.Count)
                .LessThanOrEqualTo(MaxInstructions)
                .OverridePropertyName(nameof(IExerciseDetails.Instructions))
                .WithMessage($"An exercise can have at most {MaxInstructions} instructions");

            RuleForEach(x => x.Instructions)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(300);
        });

        When(x => x.Tips is not null, () =>
        {
            RuleFor(x => x.Tips!.Count)
                .LessThanOrEqualTo(MaxTips)
                .OverridePropertyName(nameof(IExerciseDetails.Tips))
                .WithMessage($"An exercise can have at most {MaxTips} tips");

            RuleForEach(x => x.Tips)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(200);
        });
    }
}
