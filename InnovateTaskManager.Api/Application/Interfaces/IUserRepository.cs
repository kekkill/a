using Api.Domain.Entities;

namespace Api.Application.Interfaces;

public interface IUserRepository
{
    Task<UserAccount?> GetByEmailAsync(string email);

    Task AddAsync(UserAccount user);

    Task SaveChangesAsync();
}
