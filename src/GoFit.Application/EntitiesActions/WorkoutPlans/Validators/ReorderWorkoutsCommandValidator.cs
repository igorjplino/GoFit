using FluentValidation;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Validators;

public class ReorderWorkoutsCommandValidator : AbstractValidator<ReorderWorkoutsCommand>
{
    public const string DuplicateWorkoutMessage = "Each workout can appear only once in the new order.";

    public ReorderWorkoutsCommandValidator(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        Include(new NoWorkoutInProgressValidator<ReorderWorkoutsCommand>(workoutTrackingRepository, currentActor));

        RuleFor(x => x.WorkoutIds)
            .NotEmpty()
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage(DuplicateWorkoutMessage);
    }
}
