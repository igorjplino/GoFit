namespace GoFit.Application.Models;

/// <summary>
/// Paging for list queries. The properties are <c>init</c>-settable because FastEndpoints binds
/// query-string values through property setters; constructor parameters are never bound.
/// </summary>
public record BaseFilters
{
    private const int MaxPageSize = 50;

    private readonly int _pageNumber = 1;
    private readonly int _pageSize = 10;

    // Out-of-range values would otherwise reach the query as a negative offset.
    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = Math.Max(1, value);
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    public int Skip => (PageNumber - 1) * PageSize;
}
