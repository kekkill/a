namespace InnovateTaskManagerApp.Application.Models
{
    public sealed class TaskReferenceData
    {
        public IReadOnlyList<PriorityResponse> Priorities { get; init; } = Array.Empty<PriorityResponse>();
        public IReadOnlyList<ProcessResponse> Processes { get; init; } = Array.Empty<ProcessResponse>();
        public IReadOnlyList<UserLookupResponse> Workers { get; init; } = Array.Empty<UserLookupResponse>();
        public int? DefaultAssignedUserId { get; init; }
    }
}