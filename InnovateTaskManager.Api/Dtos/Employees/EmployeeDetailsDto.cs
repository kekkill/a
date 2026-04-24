using Api.Dtos.Tasks;

namespace Api.Dtos.Employees;

public sealed class EmployeeDetailsDto
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public string Speciality { get; init; } = string.Empty;

    public DateTime EmploymentDate { get; init; }

    public bool HasAvatar { get; init; }

    public string? AvatarUrl { get; init; }

    public IReadOnlyCollection<TaskListItemDto> Tasks { get; init; } = Array.Empty<TaskListItemDto>();
}