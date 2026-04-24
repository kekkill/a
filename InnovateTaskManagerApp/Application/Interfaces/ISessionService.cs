namespace Client.Application.Interfaces;

public interface ISessionService
{
    string? AccessToken { get; }

    string? Email { get; }

    DateTime? ExpiresAtUtc { get; }

    bool IsAuthenticated { get; }

    void SetSession(string accessToken, string email, DateTime expiresAtUtc);

    void Clear();
}