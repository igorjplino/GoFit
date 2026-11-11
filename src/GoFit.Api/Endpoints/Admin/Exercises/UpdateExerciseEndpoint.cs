using GoFit.Application.Common;
using GoFit.Application.EntitiesActions.Exercises.Commands;
using GoFit.Domain.Authorization;

namespace GoFit.Api.Endpoints.Admin.Exercises;

public class UpdateExerciseEndpoint :
    BaseEndpoint<UpdateExerciseCommand, UpdateExerciseCommand>
{
    public UpdateExerciseEndpoint(ILogger<UpdateExerciseEndpoint> logger)
        : base(logger)
    { }

    public override void Configure()
    {
        Put("exercises/{ExerciseId}");
        Group<AdminGroup>();
        Permissions(AppPermissions.Exercises.Edit);
    }

    public override async Task HandleAsync(UpdateExerciseCommand req, CancellationToken ct)
    {
        Result<UpdateExerciseCommand> result = await Mediator.Send(req, ct);

        await HandleResultResponse(result, ct);
    }
}
