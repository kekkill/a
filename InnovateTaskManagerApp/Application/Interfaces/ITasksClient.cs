using Client.Application.Models;

namespace Client.Application.Interfaces;

public interface ITasksClient
{
    Task<PagedResultModel<TaskListItemModel>> SearchAsync(
        TaskSearchModel request,
        CancellationToken cancellationToken = default);

    Task<TaskDetailsModel> CreateAsync(
        SaveTaskModel request,
        CancellationToken cancellationToken = default);

    Task<TaskDetailsModel> UpdateAsync(
        int id,
        SaveTaskModel request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}