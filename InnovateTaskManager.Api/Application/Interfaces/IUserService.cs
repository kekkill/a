using Api.Dtos;

namespace Api.Application.Interfaces;

public interface IUserService
{
    Task<List<UserLookupResponse>> GetWorkers();
}