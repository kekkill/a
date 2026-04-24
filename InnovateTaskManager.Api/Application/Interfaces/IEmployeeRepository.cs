using Api.Domain.Entities;
using Api.Dtos.Employees;

namespace Api.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<(IReadOnlyCollection<Employee> Items, int TotalCount)> SearchAsync(
        EmployeeSearchDto request,
        CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdWithTasksAsync(int id, CancellationToken cancellationToken = default);

    Task<Employee?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);

    void Remove(Employee employee);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}