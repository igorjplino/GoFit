using GoFit.Application;
using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Common.PipelineBehaviours;
using GoFit.Application.EntitiesActions.Roles.Dtos;
using GoFit.Application.EntitiesActions.Roles.Queries;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Authorization;
using GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;
using GoFit.Application.Interfaces;
using GoFit.Application.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GoFit.Api.UnitTests;

/// <summary>
/// Guards the open-generic behaviour and authorizer registration. If either assumption is wrong, every
/// MediatR send in the app breaks, and nothing else in the suite would catch it.
/// </summary>
public class DependencyInjectionTests
{
    // GetRolesQuery deliberately: it has no validator and no authorizer, so resolving its pipeline needs
    // nothing but a logger and the actor stub.
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddSingleton(new Mock<ICurrentActor>(MockBehavior.Loose).Object);
        services.AddSingleton(new Mock<IWorkoutTrackingRepository>(MockBehavior.Loose).Object);
        services.AddApplicationServices();

        return services.BuildServiceProvider();
    }

    [Fact]
    [Trait("DependencyInjection", "Pipeline")]
    public void AuthorizationBehaviour_ShouldRunBeforeValidationBehaviour()
    {
        using var provider = BuildProvider();

        var behaviours = provider
            .GetServices<IPipelineBehavior<GetRolesQuery, Result<List<RoleDto>>>>()
            .Select(x => x.GetType().GetGenericTypeDefinition())
            .ToList();

        var authorization = behaviours.IndexOf(typeof(AuthorizationBehaviour<,>));
        var validation = behaviours.IndexOf(typeof(ValidationBehaviour<,>));

        Assert.True(authorization >= 0, "AuthorizationBehaviour is not in the pipeline.");
        Assert.True(validation >= 0, "ValidationBehaviour is not in the pipeline.");

        // Order matters: run the other way round, an ownership failure would be pre-empted by a validation
        // error and come back as a 400 again.
        Assert.True(
            authorization < validation,
            "AuthorizationBehaviour must be registered before ValidationBehaviour.");
    }

    [Fact]
    [Trait("DependencyInjection", "Pipeline")]
    public void OpenGenericAuthorizer_ShouldOnlyResolveForRequestsThatSatisfyItsConstraint()
    {
        // One authorizer class covers every request implementing a marker, registered open-generically. That
        // only works because the container skips an open implementation whose generic constraint the requested
        // type does not satisfy - if it ever stopped doing so, resolving ANY unrelated request would throw.
        var services = new ServiceCollection();
        services.AddScoped(typeof(IRequestAuthorizer<>), typeof(MarkedRequestAuthorizer<>));

        using var provider = services.BuildServiceProvider();

        Assert.Empty(provider.GetServices<IRequestAuthorizer<UnmarkedRequest>>());
        Assert.Single(provider.GetServices<IRequestAuthorizer<MarkedRequest>>());
    }

    [Fact]
    [Trait("DependencyInjection", "Pipeline")]
    public void WorkoutTrackingOwnershipAuthorizer_ShouldResolveOnlyForTrackingCommands()
    {
        // The same skipping behaviour as above, but against the real registration in AddApplicationServices.
        using var provider = BuildProvider();

        Assert.Empty(provider.GetServices<IRequestAuthorizer<GetRolesQuery>>());

        var authorizer = Assert.Single(provider.GetServices<IRequestAuthorizer<CancelWorkoutTrackingCommand>>());
        Assert.IsType<WorkoutTrackingOwnershipAuthorizer<CancelWorkoutTrackingCommand>>(authorizer);
    }

    private interface IMarker;

    private record MarkedRequest : IMarker;

    private record UnmarkedRequest;

    private sealed class MarkedRequestAuthorizer<TRequest> : IRequestAuthorizer<TRequest>
        where TRequest : IMarker
    {
        public Task<AuthorizationResult> AuthorizeAsync(TRequest request, CancellationToken ct)
            => Task.FromResult(AuthorizationResult.Allow());
    }
}
