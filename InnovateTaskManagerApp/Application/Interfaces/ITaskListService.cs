using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface ITaskListService
    {
        Task<TaskListLoadResult> LoadAsync(int? taskIdToSelect);
    }
}