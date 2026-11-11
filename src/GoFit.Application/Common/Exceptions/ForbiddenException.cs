namespace GoFit.Application.Common.Exceptions;

/// <summary>
/// The caller is known but may not do this. Mapped to 403 by the endpoint bases.
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}
