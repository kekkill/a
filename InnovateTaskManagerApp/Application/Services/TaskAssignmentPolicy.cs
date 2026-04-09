using Client.Resources;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;

namespace InnovateTaskManagerApp.Application.Services
{
    public sealed class TaskAssignmentPolicy : ITaskAssignmentPolicy
    {
        private readonly AuthSession _session;

        public TaskAssignmentPolicy(AuthSession session)
        {
            _session = session;
        }

        private bool IsWorker =>
            string.Equals(_session.CurrentRole, "Worker", StringComparison.OrdinalIgnoreCase);

        public bool CanChooseWorker()
        {
            return !IsWorker;
        }

        public int? GetDefaultAssignedUserId()
        {
            return IsWorker ? _session.CurrentUserId : null;
        }

        public IReadOnlyList<UserLookupResponse> BuildAvailableWorkers(IEnumerable<UserLookupResponse> workersFromApi)
        {
            if (!IsWorker)
            {
                return workersFromApi.ToList();
            }

            if (!_session.CurrentUserId.HasValue)
            {
                return Array.Empty<UserLookupResponse>();
            }

            return new List<UserLookupResponse>
            {
                new()
                {
                    Id = _session.CurrentUserId.Value,
                    UserName = _session.CurrentUser?.UserName ?? ComfortLocalization.Get("Common_Me"),
                    Role = _session.CurrentRole ?? "Worker"
                }
            };
        }

        public int? ResolveAssignedUserIdForCreate(int? selectedUserId)
        {
            return IsWorker ? _session.CurrentUserId : selectedUserId;
        }

        public int? ResolveAssignedUserIdForUpdate(TaskResponse? selectedTask, int? selectedUserId)
        {
            if (selectedTask == null)
            {
                return null;
            }

            if (IsWorker)
            {
                return _session.CurrentUserId ?? selectedTask.AssignedToUserId;
            }

            return selectedUserId ?? selectedTask.AssignedToUserId;
        }
    }
}