using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Common.PipelineBehaviours;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces.Services;
using GoFit.Application.Services;

namespace GoFit.Application;
public static class ConfigureService
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            // Registration order is pipeline order. Both behaviours are open-generic because every request in
            // this assembly returns a Result<T>, so a new command is covered without registering it here.
            cfg.AddOpenBehavior(typeof(AuthorizationBehaviour<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
        });

        // One open registration covers every IWorkoutTrackingCommand: the container skips an open
        // implementation whose constraint the request type does not satisfy (guarded by DependencyInjectionTests).
        services.AddScoped(typeof(IRequestAuthorizer<>), typeof(WorkoutTrackingOwnershipAuthorizer<>));
        services.AddScoped<IRequestAuthorizer<StartWorkoutTrackingCommand>, StartWorkoutTrackingAuthorizer>();

        services.AddScoped<IAuthorizationService, AuthorizationService>();

        return services;
    }
}
