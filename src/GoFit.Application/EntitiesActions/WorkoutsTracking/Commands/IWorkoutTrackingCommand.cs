using GoFit.Application.Common.Authorization;

namespace GoFit.Application.EntitiesActions.WorkoutsTracking.Commands;

/// <summary>
/// A command that changes an existing workout tracking on behalf of the calling user.
/// WorkoutTrackingOwnershipAuthorizer enforces ownership for every such command.
/// </summary>
public interface IWorkoutTrackingCommand : IRequireAthlete
{
    Guid WorkoutsTrackingId { get; }
}
