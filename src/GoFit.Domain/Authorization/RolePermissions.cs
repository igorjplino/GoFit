namespace GoFit.Domain.Authorization;

/// <summary>
/// Single source of truth for which permissions each role grants.
/// Adding a new role only requires a constant in <see cref="AppRoles"/> and an entry here -
/// no authorization logic elsewhere needs to change.
/// </summary>
public static class RolePermissions
{
    private static readonly IReadOnlyDictionary<string, string[]> Map = new Dictionary<string, string[]>
    {
        // Admins manage the platform; training is the Athlete app's audience, so it is not granted here.
        [AppRoles.Admin] = new[]
        {
            AppPermissions.Exercises.View,
            AppPermissions.Exercises.Create,
            AppPermissions.Exercises.Edit,
            AppPermissions.Exercises.Delete,
            AppPermissions.Users.View,
            AppPermissions.Users.Create,
            AppPermissions.Users.Edit,
            AppPermissions.Users.Disable,
            AppPermissions.RoleManagement.View,
            AppPermissions.RoleManagement.ManageUserRoles,
            AppPermissions.RoleManagement.ManagePermissions,
            AppPermissions.Profile.View,
            AppPermissions.Profile.Edit
        },

        [AppRoles.Athlete] = new[]
        {
            AppPermissions.Training.ViewWorkouts,
            AppPermissions.Training.CreateWorkouts,
            AppPermissions.Training.EditWorkouts,
            AppPermissions.Training.ViewWorkoutPlans,
            AppPermissions.Training.CreateWorkoutPlans,
            AppPermissions.Training.EditWorkoutPlans,
            AppPermissions.Training.ViewWorkoutTracking,
            AppPermissions.Training.StartWorkoutTracking,
            AppPermissions.Training.EditWorkoutTracking,
            AppPermissions.Profile.View,
            AppPermissions.Profile.Edit
        }
    };

    public static IReadOnlyList<string> For(string role)
    {
        return Map.TryGetValue(role, out var permissions) ? permissions : Array.Empty<string>();
    }
}
