using Api.Domain.Entities;
using Api.Dtos.Tasks;

namespace Api.Application.Interfaces;

public interface ITaskRepository
{
    Task<(IReadOnlyCollection<EmployeeTask> Items, int TotalCount)> SearchAsync(
        TaskSearchDto request,
        CancellationToken cancellationToken = default);

    Task<EmployeeTask?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<EmployeeTask?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(EmployeeTask task, CancellationToken cancellationToken = default);

    void Remove(EmployeeTask task);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}