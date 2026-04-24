using Api.Domain.Enums;

namespace Api.Dtos.Tasks;

public sealed class TaskSearchDto
{
    public string? Search { get; set; }

    public int? EmployeeId { get; set; }

    public TaskItemStatus? Status { get; set; }

    public TaskItemPriority? Priority { get; set; }

    public DateTime? DueDateFrom { get; set; }

    public DateTime? DueDateTo { get; set; }

    public string? SortBy { get; set; } = "dueDate";

    public bool SortDescending { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}