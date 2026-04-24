using Client.Application.Interfaces;

namespace Client.Application.Services;

public sealed class SessionService : ISessionService
{
    public string? AccessToken { get; private set; }

    public string? Email { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(AccessToken)
        && ExpiresAtUtc.HasValue
        && ExpiresAtUtc.Value > DateTime.UtcNow;

    public void SetSession(string accessToken, string email, DateTime expiresAtUtc)
    {
        AccessToken = accessToken;
        Email = email;
        ExpiresAtUtc = expiresAtUtc;
    }

    public void Clear()
    {
        AccessToken = null;
        Email = null;
        ExpiresAtUtc = null;
    }
}