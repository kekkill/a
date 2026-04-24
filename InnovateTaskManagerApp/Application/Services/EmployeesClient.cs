using Client.Application.Interfaces;
using Client.Application.Models;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Client.Application.Services;

public sealed class EmployeesClient : BaseApiClient, IEmployeesClient
{
    public EmployeesClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
    }

    public async Task<PagedResultModel<EmployeeListItemModel>> SearchAsync(
        EmployeeSearchModel request,
        CancellationToken cancellationToken = default)
    {
        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        var result = await GetAsync<PagedResultModel<EmployeeListItemModel>>(
            $"api/employees?{query}",
            cancellationToken);

        foreach (var item in result.Items)
        {
            if (!string.IsNullOrWhiteSpace(item.AvatarUrl))
            {
                item.AvatarUrl = BuildAbsoluteUrl(item.AvatarUrl);
            }
        }

        return result;
    }

    public async Task<IReadOnlyCollection<EmployeeLookupModel>> GetLookupAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await SearchAsync(new EmployeeSearchModel
        {
            Page = 1,
            PageSize = 1000
        }, cancellationToken);

        return result.Items
            .OrderBy(x => x.Name)
            .Select(x => new EmployeeLookupModel
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToArray();
    }

    public Task<EmployeeDetailsModel> CreateAsync(
        SaveEmployeeModel request,
        CancellationToken cancellationToken = default)
    {
        return PostAsync<SaveEmployeeModel, EmployeeDetailsModel>(
            "api/employees",
            request,
            cancellationToken);
    }

    public Task<EmployeeDetailsModel> UpdateAsync(
        int id,
        SaveEmployeeModel request,
        CancellationToken cancellationToken = default)
    {
        return PutAsync<SaveEmployeeModel, EmployeeDetailsModel>(
            $"api/employees/{id}",
            request,
            cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return DeleteAsync($"api/employees/{id}", cancellationToken);
    }

    public async Task UploadAvatarAsync(int id, string filePath, CancellationToken cancellationToken = default)
    {
        await using var fileStream = File.OpenRead(filePath);

        var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType = MediaTypeHeaderValue.Parse(GetImageContentType(filePath));

        using var content = new MultipartFormDataContent();
        content.Add(streamContent, "file", Path.GetFileName(filePath));

        await PostMultipartAsync($"api/employees/{id}/avatar", content, cancellationToken);
    }

    private static string GetImageContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".bmp" => "image/bmp",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };
    }
}