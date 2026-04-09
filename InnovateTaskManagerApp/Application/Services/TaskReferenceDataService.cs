using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;

namespace InnovateTaskManagerApp.Application.Services
{
    public sealed class TaskReferenceDataService : ITaskReferenceDataService
    {
        private readonly IPrioritiesClient _prioritiesClient;
        private readonly IProcessesClient _processesClient;
        private readonly IUsersClient _usersClient;
        private readonly ITaskAssignmentPolicy _taskAssignmentPolicy;

        public TaskReferenceDataService(
            IPrioritiesClient prioritiesClient,
            IProcessesClient processesClient,
            IUsersClient usersClient,
            ITaskAssignmentPolicy taskAssignmentPolicy)
        {
            _prioritiesClient = prioritiesClient;
            _processesClient = processesClient;
            _usersClient = usersClient;
            _taskAssignmentPolicy = taskAssignmentPolicy;
        }

        public async Task<TaskReferenceData> LoadAsync()
        {
            Task<List<PriorityResponse>> prioritiesTask = _prioritiesClient.GetAll();
            Task<List<ProcessResponse>> processesTask = _processesClient.GetMyProcesses();
            Task<List<UserLookupResponse>> workersTask = _taskAssignmentPolicy.CanChooseWorker()
                ? _usersClient.GetWorkers()
                : Task.FromResult(new List<UserLookupResponse>());

            await Task.WhenAll(prioritiesTask, processesTask, workersTask);

            return new TaskReferenceData
            {
                Priorities = prioritiesTask.Result,
                Processes = processesTask.Result,
                Workers = _taskAssignmentPolicy.BuildAvailableWorkers(workersTask.Result),
                DefaultAssignedUserId = _taskAssignmentPolicy.GetDefaultAssignedUserId()
            };
        }
    }
}