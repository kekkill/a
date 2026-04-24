namespace Client.Application.Models;

public enum TaskItemStatus
{
    Pending = 1,
    InProgress = 2,
    Completed = 3
}

public enum TaskItemPriority
{
    Low = 1,
    Medium = 2,
    High = 3
}

public sealed class TaskListItemModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskItemStatus Status { get; set; }

    public TaskItemPriority Priority { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaskDetailsModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskItemStatus Status { get; set; }

    public TaskItemPriority Priority { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class SaveTaskModel
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskItemStatus Status { get; set; }

    public TaskItemPriority Priority { get; set; }

    public int EmployeeId { get; set; }
}

public sealed class TaskSearchModel
{
    public string? Search { get; set; }

    public int? EmployeeId { get; set; }

    public TaskItemStatus? Status { get; set; }

    public TaskItemPriority? Priority { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 100;
}