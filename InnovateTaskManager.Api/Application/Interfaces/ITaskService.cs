using Api.Dtos.Common;
using Api.Dtos.Tasks;

namespace Api.Application.Interfaces;

public interface ITaskService
{
    Task<PagedResultDto<TaskListItemDto>> SearchAsync(TaskSearchDto request, CancellationToken cancellationToken = default);

    Task<TaskDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TaskDetailsDto> CreateAsync(CreateTaskDto request, CancellationToken cancellationToken = default);

    Task<TaskDetailsDto> UpdateAsync(int id, UpdateTaskDto request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}