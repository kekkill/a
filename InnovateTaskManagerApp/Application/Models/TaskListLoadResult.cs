namespace InnovateTaskManagerApp.Application.Models
{
    public sealed class TaskListLoadResult
    {
        public IReadOnlyList<TaskResponse> Tasks { get; init; } = Array.Empty<TaskResponse>();
        public TaskResponse? SelectedTask { get; init; }
    }
}