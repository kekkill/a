using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserAccount?> GetByEmailAsync(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return _dbContext.UserAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail);
    }

    public Task AddAsync(UserAccount user)
    {
        return _dbContext.UserAccounts.AddAsync(user).AsTask();
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}
