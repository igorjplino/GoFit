using GoFit.Application.Common;
using GoFit.Application.Common.Authorization;
using GoFit.Application.Common.Exceptions;
using GoFit.Application.Common.PipelineBehaviours;
using GoFit.Application.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;

namespace GoFit.Api.UnitTests.PipelineBehaviours;

public class AuthorizationBehaviourTests
{
    private static readonly Guid AthleteId = Guid.NewGuid();

    private readonly Mock<ICurrentActor> _currentActorMock = new(MockBehavior.Strict);

    public record PlainRequest : IRequest<Result<Guid>>;

    public record ActorRequest : IRequest<Result<Guid>>, IRequireActor;

    public record AthleteRequest : IRequest<Result<Guid>>, IRequireAthlete;

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenRequestNeedsAnActorAndThereIsNone_ShouldFailUnauthenticatedWithoutCallingTheHandler()
    {
        _currentActorMock.Setup(x => x.UserId).Returns((string?)null);

        var handlerCalls = 0;
        var result = await Handle(new ActorRequest(), () => handlerCalls++);

        Assert.True(result.IsError);
        Assert.IsType<UnauthenticatedException>(Error(result));
        Assert.Equal(0, handlerCalls);
    }

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenRequestNeedsAnAthleteAndTheAccountHasNone_ShouldFailForbidden()
    {
        _currentActorMock.Setup(x => x.UserId).Returns("app-user-1");
        _currentActorMock.Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var handlerCalls = 0;
        var result = await Handle(new AthleteRequest(), () => handlerCalls++);

        Assert.True(result.IsError);
        Assert.IsType<ForbiddenException>(Error(result));
        Assert.Equal(0, handlerCalls);
    }

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenAnAuthorizerForbids_ShouldFailForbiddenWithItsReason()
    {
        var handlerCalls = 0;
        var result = await Handle(
            new PlainRequest(),
            () => handlerCalls++,
            new StubAuthorizer<PlainRequest>(AuthorizationResult.Forbid("Not yours.")));

        Assert.True(result.IsError);
        var error = Assert.IsType<ForbiddenException>(Error(result));
        Assert.Equal("Not yours.", error.Message);
        Assert.Equal(0, handlerCalls);
    }

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenTheFirstAuthorizerForbids_ShouldNotRunTheRest()
    {
        var second = new StubAuthorizer<PlainRequest>(AuthorizationResult.Allow());

        await Handle(
            new PlainRequest(),
            () => { },
            new StubAuthorizer<PlainRequest>(AuthorizationResult.Forbid("Not yours.")),
            second);

        Assert.Equal(0, second.Calls);
    }

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenEverythingAllows_ShouldCallTheHandlerOnce()
    {
        _currentActorMock.Setup(x => x.UserId).Returns("app-user-1");
        _currentActorMock.Setup(x => x.GetAthleteIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(AthleteId);

        var handlerCalls = 0;
        var result = await Handle(
            new AthleteRequest(),
            () => handlerCalls++,
            new StubAuthorizer<AthleteRequest>(AuthorizationResult.Allow()));

        Assert.False(result.IsError);
        Assert.Equal(1, handlerCalls);
    }

    [Fact]
    [Trait("Authorization", "Behaviour")]
    public async Task WhenRequestIsUnmarked_ShouldNotResolveTheActorAtAll()
    {
        // Strict mock: any call to ICurrentActor here would throw. An unmarked request such as LoginCommand
        // must not pay for a user lookup.
        var result = await Handle(new PlainRequest(), () => { });

        Assert.False(result.IsError);
    }

    private async Task<Result<Guid>> Handle<TRequest>(
        TRequest request,
        Action onHandler,
        params IRequestAuthorizer<TRequest>[] authorizers)
        where TRequest : notnull
    {
        var behaviour = new AuthorizationBehaviour<TRequest, Result<Guid>>(
            NullLogger<AuthorizationBehaviour<TRequest, Result<Guid>>>.Instance,
            _currentActorMock.Object,
            authorizers);

        return await behaviour.Handle(
            request,
            _ =>
            {
                onHandler();
                return Task.FromResult<Result<Guid>>(Guid.NewGuid());
            },
            CancellationToken.None);
    }

    private static Exception? Error(Result<Guid> result)
        => result.Match<Exception?>(_ => null, error => error);

    private sealed class StubAuthorizer<TRequest> : IRequestAuthorizer<TRequest>
    {
        private readonly AuthorizationResult _result;

        public StubAuthorizer(AuthorizationResult result) => _result = result;

        public int Calls { get; private set; }

        public Task<AuthorizationResult> AuthorizeAsync(TRequest request, CancellationToken ct)
        {
            Calls++;
            return Task.FromResult(_result);
        }
    }
}
