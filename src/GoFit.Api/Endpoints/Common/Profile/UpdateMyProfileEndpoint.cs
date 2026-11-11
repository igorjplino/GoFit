using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Profile.Commands;
using GoFit.Application.EntitiesActions.Profile.Dtos;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Common.Profile;

public class UpdateMyProfileEndpoint :
    BaseEndpoint<UpdateMyProfileCommand, ProfileDto>
{
    public UpdateMyProfileEndpoint(ILogger<UpdateMyProfileEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Put("profile");
        Permissions(AppPermissions.Profile.Edit);
    }

    public override async Task HandleAsync(UpdateMyProfileCommand req, CancellationToken ct)
    {
        Result<ProfileDto> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
