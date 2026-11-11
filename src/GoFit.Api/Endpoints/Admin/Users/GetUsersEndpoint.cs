using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Users.Dtos;
using GoFit.Application.EntitiesActions.Users.Queries;
using GoFit.Application.Models;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Admin.Users;

public class GetUsersEndpoint :
    BaseEndpoint<GetUsersQuery, PaginatedResult<UserSummaryDto>>
{
    public GetUsersEndpoint(ILogger<GetUsersEndpoint> logger)
        : base(logger)
    { }

    public override void Configure()
    {
        Get("users");
        Group<AdminGroup>();
        Permissions(AppPermissions.Users.View);
    }

    public override async Task HandleAsync(GetUsersQuery req, CancellationToken ct)
    {
        Result<PaginatedResult<UserSummaryDto>> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
