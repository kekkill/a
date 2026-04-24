using Api.Dtos.Common;
using Api.Dtos.Employees;

namespace Api.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResultDto<EmployeeListItemDto>> SearchAsync(EmployeeSearchDto request, CancellationToken cancellationToken = default);

    Task<EmployeeDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<EmployeeDetailsDto> CreateAsync(CreateEmployeeDto request, CancellationToken cancellationToken = default);

    Task<EmployeeDetailsDto> UpdateAsync(int id, UpdateEmployeeDto request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task UploadAvatarAsync(
        int id,
        byte[] content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<(byte[] Content, string ContentType)> GetAvatarAsync(int id, CancellationToken cancellationToken = default);
}