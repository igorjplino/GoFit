using GoFit.Application.EntitiesActions.Users.Dtos;

namespace GoFit.Application.Interfaces;

/// <summary>Read-only listing of the identity users, for the admin app.</summary>
public interface IUserDirectory
{
    /// <summary>One page of users with their role, ordered by display name then email.</summary>
    Task<(List<UserSummaryDto> Items, int Total)> ListUsersPageAsync(int skip, int take, CancellationToken cancellationToken);
}
