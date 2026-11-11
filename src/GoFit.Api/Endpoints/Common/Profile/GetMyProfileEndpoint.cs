using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Profile.Dtos;
using GoFit.Application.EntitiesActions.Profile.Queries;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Common.Profile;

public class GetMyProfileEndpoint :
    BaseEndpointWithoutRequest<ProfileDto>
{
    public GetMyProfileEndpoint(ILogger<GetMyProfileEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Get("profile");
        Permissions(AppPermissions.Profile.View);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        Result<ProfileDto> result = await Mediator.Send(new GetMyProfileQuery(), ct);

        await HandleResultResponse(result, ct);
    }
}
