using GoFit.Application.Common.Authorization;
using GoFit.Application.Common.Exceptions;
using GoFit.Application.Extentions;
using GoFit.Application.Interfaces.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GoFit.Application.Common.PipelineBehaviours;

/// <summary>
/// Answers "may this caller do this at all" before ValidationBehaviour answers "is this request well formed".
/// Registered first in ConfigureService so an ownership failure surfaces as 403 rather than a validation 400.
/// </summary>
public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResultOf<TResponse>
{
    private readonly ILogger<AuthorizationBehaviour<TRequest, TResponse>> _logger;
    private readonly ICurrentActor _currentActor;
    private readonly IEnumerable<IRequestAuthorizer<TRequest>> _authorizers;

    public AuthorizationBehaviour(
        ILogger<AuthorizationBehaviour<TRequest, TResponse>> logger,
        ICurrentActor currentActor,
        IEnumerable<IRequestAuthorizer<TRequest>> authorizers)
    {
        _logger = logger;
        _currentActor = currentActor;
        _authorizers = authorizers;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is IRequireActor && _currentActor.UserId is null)
        {
            _logger.RequestHasNoActor(request.GetType().FullName ?? string.Empty);
            return TResponse.FromError(new UnauthenticatedException());
        }

        if (request is IRequireAthlete
            && await _currentActor.GetAthleteIdAsync(cancellationToken) is null)
        {
            return TResponse.FromError(
                new ForbiddenException("No athlete is linked to the current account."));
        }

        foreach (var authorizer in _authorizers)
        {
            var result = await authorizer.AuthorizeAsync(request, cancellationToken);

            if (!result.IsAllowed)
            {
                _logger.RequestForbidden(request.GetType().FullName ?? string.Empty, result.Reason);
                return TResponse.FromError(new ForbiddenException(result.Reason));
            }
        }

        return await next();
    }
}
