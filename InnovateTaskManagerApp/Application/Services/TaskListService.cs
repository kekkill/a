using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Services
{
    public sealed class TaskListService : ITaskListService
    {
        private readonly ITasksClient _tasksClient;

        public TaskListService(ITasksClient tasksClient)
        {
            _tasksClient = tasksClient;
        }

        public async Task<TaskListLoadResult> LoadAsync(int? taskIdToSelect)
        {
            List<TaskResponse> tasks = await _tasksClient.GetMyTasks();

            TaskResponse? selectedTask = null;
            if (taskIdToSelect.HasValue)
            {
                selectedTask = tasks.FirstOrDefault(x => x.Id == taskIdToSelect.Value);
            }

            return new TaskListLoadResult
            {
                Tasks = tasks,
                SelectedTask = selectedTask
            };
        }
    }
}