using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Api.Application.Security;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace Tests;

public class JwtTokenServiceTests
{
    [Fact]
    public void CreateToken_ValidSettings_ReturnsJwtWithExpectedClaims()
    {
        var config = BuildConfig(
            issuer: "test-issuer",
            audience: "test-audience",
            key: "12345678901234567890123456789012",
            expiresMinutes: "60");

        var sut = new JwtTokenService(config);

        var user = new User
        {
            Id = 42,
            UserName = "john",
            Role = UserRoles.Manager
        };

        var token = sut.CreateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("test-issuer", jwt.Issuer);
        Assert.Contains("test-audience", jwt.Audiences);
        Assert.Equal("42", jwt.Claims.First(x => x.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("john", jwt.Claims.First(x => x.Type == JwtRegisteredClaimNames.UniqueName).Value);
        Assert.Equal("john", jwt.Claims.First(x => x.Type == "username").Value);
        Assert.Equal(UserRoles.Manager, jwt.Claims.First(x => x.Type == ClaimTypes.Role).Value);
        Assert.NotNull(jwt.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti));
    }

    [Fact]
    public void CreateToken_MissingIssuerAudienceOrKey_ThrowsInvalidOperationException()
    {
        var config = BuildConfig(
            issuer: null,
            audience: "test-audience",
            key: "12345678901234567890123456789012",
            expiresMinutes: "60");

        var sut = new JwtTokenService(config);

        var user = new User
        {
            Id = 1,
            UserName = "john",
            Role = UserRoles.Worker
        };

        var ex = Assert.Throws<InvalidOperationException>(() => sut.CreateToken(user));

        Assert.Equal("Jwt settings are not configured (Issuer/Audience/Key).", ex.Message);
    }

    private static IConfiguration BuildConfig(
        string? issuer,
        string? audience,
        string? key,
        string expiresMinutes)
    {
        var data = new Dictionary<string, string?>()
        {
            ["Jwt:ExpiresMinutes"] = expiresMinutes
        };

        if (issuer is not null) data["Jwt:Issuer"] = issuer;
        if (audience is not null) data["Jwt:Audience"] = audience;
        if (key is not null) data["Jwt:Key"] = key;

        return new ConfigurationBuilder()
            .AddInMemoryCollection(data)
            .Build();
    }
}