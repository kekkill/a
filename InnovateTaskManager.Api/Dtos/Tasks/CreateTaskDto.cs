using System.ComponentModel.DataAnnotations;
using Api.Domain.Enums;

namespace Api.Dtos.Tasks;

public sealed class CreateTaskDto
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [EnumDataType(typeof(TaskItemStatus))]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    [EnumDataType(typeof(TaskItemPriority))]
    public TaskItemPriority Priority { get; set; } = TaskItemPriority.Medium;

    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }
}