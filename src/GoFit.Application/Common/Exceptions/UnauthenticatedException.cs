namespace GoFit.Application.Common.Exceptions;

/// <summary>
/// The request needs an actor and the caller has no valid credentials. Mapped to 401 by the endpoint bases.
/// </summary>
public class UnauthenticatedException : Exception
{
    private const string DefaultMessage = "You must be signed in to perform this action.";

    public UnauthenticatedException(string message = DefaultMessage) : base(message)
    {
    }
}
