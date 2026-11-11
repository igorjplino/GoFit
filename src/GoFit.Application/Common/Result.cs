namespace GoFit.Application.Common;

/// <summary>
/// Lets an open-generic pipeline behaviour build a failure without knowing the concrete result type.
/// Named IResultOf, not IResult, to avoid clashing with Microsoft.AspNetCore.Http.IResult, which the Web SDK
/// puts in the implicit usings of every Api file.
/// </summary>
public interface IResultOf<TSelf> where TSelf : IResultOf<TSelf>
{
    static abstract TSelf FromError(Exception error);
}

public readonly struct Result<TValue> : IResultOf<Result<TValue>>
{
    private readonly TValue? _value;
    private readonly Exception? _error;

    private Result(TValue value)
    {
        IsError = false;
        _value = value;
        _error = default;
    }

    private Result(Exception error)
    {
        IsError = true;
        _value = default;
        _error = error;
    }

    public bool IsError { get; }

    public static implicit operator Result<TValue>(TValue value) => new (value);

    public static implicit operator Result<TValue>(Exception error) => new(error);

    /// <summary>
    /// Explicit counterpart to the implicit Exception conversion. A pipeline behaviour whose TResponse is
    /// still open cannot use the implicit operator, so it goes through IResultOf<TSelf>.FromError instead.
    /// </summary>
    public static Result<TValue> FromError(Exception error) => new(error);

    public TResult Match<TResult>(
        Func<TValue, TResult> succ,
        Func<Exception, TResult> fail)
    {
        return IsError ? fail(_error!) : succ(_value!);
    }
}
