using Api.Domain.Enums;

namespace Api.Dtos.Tasks;

public sealed class TaskDetailsDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public DateTime? DueDate { get; init; }

    public TaskItemStatus Status { get; init; }

    public TaskItemPriority Priority { get; init; }

    public int EmployeeId { get; init; }

    public string EmployeeName { get; init; } = string.Empty;

    public DateTime CreatedAtUtc { get; init; }

    public DateTime UpdatedAtUtc { get; init; }
}