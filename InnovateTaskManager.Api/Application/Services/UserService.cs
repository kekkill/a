using Api.Application.Interfaces;
using Api.Dtos;

namespace Api.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<List<UserLookupResponse>> GetWorkers()
    {
        var users = await _users.GetWorkers();

        return users
            .Select(x => new UserLookupResponse
            {
                Id = x.Id,
                UserName = x.UserName,
                Role = x.Role
            })
            .ToList();
    }
}