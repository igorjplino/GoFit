using GoFit.Application.EntitiesActions.Users.Dtos;
using GoFit.Application.EntitiesActions.Users.Queries;
using GoFit.Application.Interfaces;

namespace GoFit.Api.UnitTests.Handlers.Users;

public class GetUsersQueryHandlerTests
{
    [Fact]
    [Trait("User", "List")]
    public async Task ShouldAskForThePageWindow_AndReturnTheTotal()
    {
        var user = new UserSummaryDto { Id = "u1", DisplayName = "Ana", Email = "ana@example.com", Role = "Athlete" };

        var userDirectoryMock = new Mock<IUserDirectory>();
        userDirectoryMock
            .Setup(x => x.ListUsersPageAsync(20, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([user], 21));

        var handler = new GetUsersQueryHandler(userDirectoryMock.Object);

        var result = await handler.Handle(new GetUsersQuery { PageNumber = 3, PageSize = 10 }, CancellationToken.None);

        var page = result.Match(value => value, error => throw error);
        Assert.Equal(3, page.PageNumber);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(21, page.Total);
        Assert.Equal("Athlete", Assert.Single(page.Items).Role);
    }
}
