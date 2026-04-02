using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Application.Services;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Api.Domain.Exceptions;
using Api.Dtos;
using Moq;

namespace Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordService> _passwords = new();
    private readonly Mock<IJwtTokenService> _jwt = new();

    private AuthService CreateSut()
        => new(_users.Object, _passwords.Object, _jwt.Object);

    [Fact]
    public async Task Register_ValidRequest_CreatesWorkerWithTrimmedValues()
    {
        var sut = CreateSut();
        User? addedUser = null;

        _users.Setup(x => x.UserNameExists("john"))
            .ReturnsAsync(false);

        _passwords.Setup(x => x.Hash("secret"))
            .Returns("hashed-secret");

        _users.Setup(x => x.Add(It.IsAny<User>()))
            .Callback<User>(u => addedUser = u)
            .Returns(Task.CompletedTask);

        _users.Setup(x => x.SaveChanges())
            .Returns(Task.CompletedTask);

        await sut.Register(new RegisterRequest("  john  ", "  secret  "));

        Assert.NotNull(addedUser);
        Assert.Equal("john", addedUser!.UserName);
        Assert.Equal("hashed-secret", addedUser.PasswordHash);
        Assert.Equal(UserRoles.Worker, addedUser.Role);

        _users.Verify(x => x.UserNameExists("john"), Times.Once);
        _passwords.Verify(x => x.Hash("secret"), Times.Once);
        _users.Verify(x => x.Add(It.IsAny<User>()), Times.Once);
        _users.Verify(x => x.SaveChanges(), Times.Once);
    }

    [Fact]
    public async Task Register_DuplicateUserName_ThrowsValidationException()
    {
        var sut = CreateSut();

        _users.Setup(x => x.UserNameExists("john"))
            .ReturnsAsync(true);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Register(new RegisterRequest("john", "secret")));

        Assert.Equal("UserName already exists.", ex.Message);
        _users.Verify(x => x.Add(It.IsAny<User>()), Times.Never);
        _users.Verify(x => x.SaveChanges(), Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var sut = CreateSut();

        var user = new User
        {
            Id = 5,
            UserName = "john",
            PasswordHash = "stored-hash",
            Role = UserRoles.Manager
        };

        _users.Setup(x => x.GetByUserName("john"))
            .ReturnsAsync(user);

        _passwords.Setup(x => x.Verify(user, "secret"))
            .Returns(true);

        _jwt.Setup(x => x.CreateToken(user))
            .Returns("jwt-token");

        var response = await sut.Login(new LoginRequest("  john  ", "secret"));

        Assert.Equal("jwt-token", response.Token);
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        var sut = CreateSut();

        var user = new User
        {
            Id = 5,
            UserName = "john",
            PasswordHash = "stored-hash",
            Role = UserRoles.Worker
        };

        _users.Setup(x => x.GetByUserName("john"))
            .ReturnsAsync(user);

        _passwords.Setup(x => x.Verify(user, "wrong"))
            .Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            sut.Login(new LoginRequest("john", "wrong")));

        _jwt.Verify(x => x.CreateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Login_EmptyUserName_ThrowsValidationException()
    {
        var sut = CreateSut();

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            sut.Login(new LoginRequest("   ", "secret")));

        Assert.Equal("UserName is required.", ex.Message);
    }
}