namespace Api.Dtos.Auth;

public sealed class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponseDto
{
    public string AccessToken { get; init; } = string.Empty;

    public DateTime ExpiresAtUtc { get; init; }

    public string Email { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;
}