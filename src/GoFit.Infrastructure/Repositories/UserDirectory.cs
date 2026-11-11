using GoFit.Application.EntitiesActions.Users.Dtos;
using GoFit.Application.Interfaces;
using GoFit.Infrastructure.Contexts.IdentityDb;
using Microsoft.EntityFrameworkCore;

namespace GoFit.Infrastructure.Repositories;

public class UserDirectory : IUserDirectory
{
    private readonly AppIdentityDbContext _context;

    public UserDirectory(AppIdentityDbContext context)
    {
        _context = context;
    }

    public async Task<(List<UserSummaryDto> Items, int Total)> ListUsersPageAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var total = await _context.Users.CountAsync(cancellationToken);

        // The role comes from a correlated subquery, so the page is one SQL statement
        // rather than a role lookup per user. A user holds a single role.
        var items = await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.DisplayName)
            .ThenBy(u => u.Email)
            .Skip(skip)
            .Take(take)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                DisplayName = u.DisplayName,
                Email = u.Email ?? string.Empty,
                Role = (from userRole in _context.UserRoles
                        join role in _context.Roles on userRole.RoleId equals role.Id
                        where userRole.UserId == u.Id
                        orderby role.Name
                        select role.Name).FirstOrDefault() ?? string.Empty
            })
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
