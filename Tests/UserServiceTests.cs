using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Moq;

namespace Tests;

public class UserServiceTests
{
    [Fact]
    public async Task GetWorkers_ReturnsMappedLookupResponses()
    {
        var users = new Mock<IUserRepository>();

        users.Setup(x => x.GetWorkers())
            .ReturnsAsync(new List<User>
            {
                new() { Id = 1, UserName = "worker1", Role = UserRoles.Worker },
                new() { Id = 2, UserName = "worker2", Role = UserRoles.Worker }
            });

        var sut = new UserService(users.Object);

        var result = await sut.GetWorkers();

        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal("worker1", result[0].UserName);
        Assert.Equal(UserRoles.Worker, result[0].Role);

        Assert.Equal(2, result[1].Id);
        Assert.Equal("worker2", result[1].UserName);
        Assert.Equal(UserRoles.Worker, result[1].Role);
    }
}