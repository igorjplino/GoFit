using FluentValidation;
using GoFit.Application.EntitiesActions.WorkoutPlans.Commands;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Validators;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;

namespace GoFit.Application.EntitiesActions.WorkoutPlans.Validators;

public class UpdateWorkoutPlanCommandValidator : AbstractValidator<UpdateWorkoutPlanCommand>
{
    public UpdateWorkoutPlanCommandValidator(IWorkoutTrackingRepository workoutTrackingRepository, ICurrentActor currentActor)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        Include(new NoWorkoutInProgressValidator<UpdateWorkoutPlanCommand>(workoutTrackingRepository, currentActor));

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        When(x => x.Description is not null, () =>
        {
            RuleFor(x => x.Description)
                .MinimumLength(3)
                .MaximumLength(300);
        });
    }
}
