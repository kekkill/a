using Client.Application.Models;

namespace Client.Application.Interfaces;

public interface IEmployeesClient
{
    Task<PagedResultModel<EmployeeListItemModel>> SearchAsync(
        EmployeeSearchModel request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<EmployeeLookupModel>> GetLookupAsync(CancellationToken cancellationToken = default);

    Task<EmployeeDetailsModel> CreateAsync(
        SaveEmployeeModel request,
        CancellationToken cancellationToken = default);

    Task<EmployeeDetailsModel> UpdateAsync(
        int id,
        SaveEmployeeModel request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task UploadAvatarAsync(int id, string filePath, CancellationToken cancellationToken = default);
}