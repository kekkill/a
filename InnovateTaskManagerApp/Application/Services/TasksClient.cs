using Client.Application.Interfaces;
using Client.Application.Models;
using System.Net.Http;

namespace Client.Application.Services;

public sealed class TasksClient : BaseApiClient, ITasksClient
{
    public TasksClient(HttpClient httpClient, ISessionService sessionService)
        : base(httpClient, sessionService)
    {
    }

    public Task<PagedResultModel<TaskListItemModel>> SearchAsync(
        TaskSearchModel request,
        CancellationToken cancellationToken = default)
    {
        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["search"] = request.Search,
            ["employeeId"] = request.EmployeeId?.ToString(),
            ["status"] = request.Status.HasValue ? ((int)request.Status.Value).ToString() : null,
            ["priority"] = request.Priority.HasValue ? ((int)request.Priority.Value).ToString() : null,
            ["page"] = request.Page.ToString(),
            ["pageSize"] = request.PageSize.ToString()
        });

        return GetAsync<PagedResultModel<TaskListItemModel>>(
            $"api/tasks?{query}",
            cancellationToken);
    }

    public Task<TaskDetailsModel> CreateAsync(
        SaveTaskModel request,
        CancellationToken cancellationToken = default)
    {
        return PostAsync<SaveTaskModel, TaskDetailsModel>(
            "api/tasks",
            request,
            cancellationToken);
    }

    public Task<TaskDetailsModel> UpdateAsync(
        int id,
        SaveTaskModel request,
        CancellationToken cancellationToken = default)
    {
        return PutAsync<SaveTaskModel, TaskDetailsModel>(
            $"api/tasks/{id}",
            request,
            cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return DeleteAsync($"api/tasks/{id}", cancellationToken);
    }
}