using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Users.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Application.Models;
using MediatR;

namespace GoFit.Application.EntitiesActions.Users.Queries;

public record GetUsersQuery
    : BaseFilters,
        IRequest<Result<PaginatedResult<UserSummaryDto>>>
{ }

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<PaginatedResult<UserSummaryDto>>>
{
    private readonly IUserDirectory _userDirectory;

    public GetUsersQueryHandler(IUserDirectory userDirectory)
    {
        _userDirectory = userDirectory;
    }

    public async Task<Result<PaginatedResult<UserSummaryDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var (items, total) = await _userDirectory.ListUsersPageAsync(request.Skip, request.PageSize, cancellationToken);

        return new PaginatedResult<UserSummaryDto>(
            request.PageNumber,
            request.PageSize,
            total,
            items.AsReadOnly());
    }
}
