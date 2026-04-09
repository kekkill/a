using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface ITaskAssignmentPolicy
    {
        bool CanChooseWorker();
        int? GetDefaultAssignedUserId();
        IReadOnlyList<UserLookupResponse> BuildAvailableWorkers(IEnumerable<UserLookupResponse> workersFromApi);
        int? ResolveAssignedUserIdForCreate(int? selectedUserId);
        int? ResolveAssignedUserIdForUpdate(TaskResponse? selectedTask, int? selectedUserId);
    }
}