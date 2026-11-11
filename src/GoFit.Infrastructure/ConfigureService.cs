using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GoFit.Application.Interfaces;
using GoFit.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using GoFit.Infrastructure.Contexts.GoFitDb;
using GoFit.Infrastructure.Contexts.IdentityDb;
using GoFit.Infrastructure.Models;

namespace GoFit.Infrastructure;
public static class ConfigureService
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<Connections>(configuration.GetSection("ConnectionStrings"));
        
        services.AddDbContext<GoFitDbContext>(options =>
        {
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            options.UseSqlServer(configuration.GetConnectionString("GoFitDb"));
        });

        services.AddDbContext<AppIdentityDbContext>(options =>
        {
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            options.UseSqlServer(configuration.GetConnectionString("IdentityDb"));
        });
        
        if (Environment.GetEnvironmentVariable("EF_DESIGN_TIME") != "true")
        {
            services
                .BuildServiceProvider()
                .GetRequiredService<GoFitDbContext>()
                .ApplyMigration()
                .Seed();
        }

        services.AddScoped<IWorkoutRepository, WorkoutRepository>();
        services.AddScoped<IWorkoutTrackingRepository, WorkoutTrackingRepository>();
        services.AddScoped<IWorkoutSetTrackingRepository, WorkoutSetTrackingRepository>();
        services.AddScoped<IWorkoutPlanRepository, WorkoutPlanRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IAthleteRepository, AthleteRepository>();
        services.AddScoped<IUserDirectory, UserDirectory>();

        return services;
    }
}
