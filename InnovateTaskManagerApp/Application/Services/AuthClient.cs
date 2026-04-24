using Client.Application.Interfaces;
using Client.Application.Models;
using System.Net.Http;

namespace Client.Application.Services;

public sealed class AuthClient : BaseApiClient, IAuthClient
{
    private readonly ISessionService _sessionService;

    public AuthClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var response = await PostAsync<LoginRequestModel, LoginResponseModel>(
            "api/auth/login",
            new LoginRequestModel
            {
                Email = email,
                Password = password
            },
            cancellationToken);

        _sessionService.SetSession(response.AccessToken, response.Email, response.ExpiresAtUtc);
    }
}