using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Profile.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Common.Profile;

public class ChangeMyPasswordEndpoint :
    BaseEndpoint<ChangeMyPasswordCommand, bool>
{
    public ChangeMyPasswordEndpoint(ILogger<ChangeMyPasswordEndpoint> logger)
        : base(logger)
    {
    }

    public override void Configure()
    {
        Post("profile/change-password");
        Permissions(AppPermissions.Profile.Edit);
    }

    public override async Task HandleAsync(ChangeMyPasswordCommand req, CancellationToken ct)
    {
        Result<bool> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
