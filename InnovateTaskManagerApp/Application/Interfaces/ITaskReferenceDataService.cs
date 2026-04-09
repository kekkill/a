using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface ITaskReferenceDataService
    {
        Task<TaskReferenceData> LoadAsync();
    }
}