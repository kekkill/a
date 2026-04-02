using Api.Application.Security;
using Api.Domain.Entities;

namespace Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _sut = new();

    [Fact]
    public void Hash_SamePassword_ProducesDifferentHashes()
    {
        var hash1 = _sut.Hash("secret123");
        var hash2 = _sut.Hash("secret123");

        Assert.NotEqual(hash1, hash2);
        Assert.Equal(3, hash1.Split('.').Length);
        Assert.Equal(3, hash2.Split('.').Length);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        var user = new User
        {
            PasswordHash = _sut.Hash("secret123")
        };

        var result = _sut.Verify(user, "secret123");

        Assert.True(result);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var user = new User
        {
            PasswordHash = _sut.Hash("secret123")
        };

        var result = _sut.Verify(user, "wrong-password");

        Assert.False(result);
    }

    [Fact]
    public void Verify_MalformedHash_ReturnsFalse()
    {
        var user = new User
        {
            PasswordHash = "broken.hash"
        };

        var result = _sut.Verify(user, "secret123");

        Assert.False(result);
    }
}