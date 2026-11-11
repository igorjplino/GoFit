using FluentValidation;
using FluentValidation.Results;
using GoFit.Api.Extensions;
using GoFit.Application.Common.Exceptions;

namespace GoFit.Api.Endpoints;

/// <summary>
/// Turns a failed <see cref="Application.Common.Result{TValue}"/> into a status code, collecting the messages
/// into the endpoint's validation failures so every error has the same body shape.
/// </summary>
internal static class ResultFailureMapper
{
    public static int Map(Exception ex, List<ValidationFailure> validationFailures, ILogger logger)
    {
        switch (ex)
        {
            case UnauthenticatedException unauthenticated:
                validationFailures.Add(new ValidationFailure
                {
                    PropertyName = "Unauthenticated",
                    ErrorMessage = unauthenticated.Message
                });
                return StatusCodes.Status401Unauthorized;

            case ForbiddenException forbidden:
                validationFailures.Add(new ValidationFailure
                {
                    PropertyName = "Forbidden",
                    ErrorMessage = forbidden.Message
                });
                return StatusCodes.Status403Forbidden;

            case ValidationException validationFailure:
                validationFailures.AddRange(validationFailure.Errors);
                return StatusCodes.Status400BadRequest;

            default:
                logger.NotMappedFailResponse(ex);

                validationFailures.Add(new ValidationFailure
                {
                    PropertyName = "Unexpected",
                    ErrorMessage = "An unexpected error occurred"
                });

                return StatusCodes.Status500InternalServerError;
        }
    }
}
