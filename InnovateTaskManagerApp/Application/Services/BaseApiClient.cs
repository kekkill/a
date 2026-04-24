using Client.Application.Interfaces;
using Client.Application.Models;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Client.Application.Services;

public abstract class BaseApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ISessionService _sessionService;

    protected BaseApiClient(HttpClient httpClient, ISessionService sessionService)
    {
        _httpClient = httpClient;
        _sessionService = sessionService;
    }

    protected async Task<T> GetAsync<T>(string uri, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        return await ReadResponseAsync<T>(response, cancellationToken);
    }

    protected async Task<TResponse> PostAsync<TRequest, TResponse>(
        string uri,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Post, uri, CreateJsonContent(body));
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        return await ReadResponseAsync<TResponse>(response, cancellationToken);
    }

    protected async Task<TResponse> PutAsync<TRequest, TResponse>(
        string uri,
        TRequest body,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Put, uri, CreateJsonContent(body));
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        return await ReadResponseAsync<TResponse>(response, cancellationToken);
    }

    protected async Task DeleteAsync(string uri, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Delete, uri);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }
    }

    protected async Task PostMultipartAsync(
        string uri,
        MultipartFormDataContent content,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Post, uri, content);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }
    }

    protected string BuildAbsoluteUrl(string relativeOrAbsoluteUrl)
    {
        if (Uri.TryCreate(relativeOrAbsoluteUrl, UriKind.Absolute, out var absoluteUri))
        {
            return absoluteUri.ToString();
        }

        return new Uri(_httpClient.BaseAddress!, relativeOrAbsoluteUrl).ToString();
    }

    protected static string BuildQueryString(IEnumerable<KeyValuePair<string, string?>> values)
    {
        return string.Join("&",
            values.Where(x => !string.IsNullOrWhiteSpace(x.Value))
                .Select(x =>
                    $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}"));
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string uri, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, uri);

        if (_sessionService.IsAuthenticated)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _sessionService.AccessToken);
        }

        if (content is not null)
        {
            request.Content = content;
        }

        return request;
    }

    private static StringContent CreateJsonContent<T>(T body)
    {
        var json = JsonSerializer.Serialize(body);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<T> ReadResponseAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(content))
        {
            return default!;
        }

        var result = JsonSerializer.Deserialize<T>(content, JsonOptions);
        return result!;
    }

    private static async Task ThrowApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        string? content = null;

        try
        {
            content = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch
        {
            content = null;
        }

        if (!string.IsNullOrWhiteSpace(content))
        {
            try
            {
                var apiError = JsonSerializer.Deserialize<ApiErrorModel>(content, JsonOptions);
                if (apiError is not null)
                {
                    var details = apiError.Details is { Count: > 0 }
                        ? Environment.NewLine + string.Join(Environment.NewLine, apiError.Details)
                        : string.Empty;

                    throw new ApiException($"{apiError.Message}{details}");
                }
            }
            catch (JsonException)
            {
            }
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new ApiException("Authorization failed. Please log in again.");
        }

        throw new ApiException($"Server returned status code {(int)response.StatusCode}.");
    }
}