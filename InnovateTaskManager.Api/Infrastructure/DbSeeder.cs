using Api.Application.Security;
using Api.Data;
using Api.Domain.Entities;
using Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure;

public sealed class DbSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        AppDbContext dbContext,
        IPasswordService passwordService,
        ILogger<DbSeeder> logger)
    {
        _dbContext = dbContext;
        _passwordService = passwordService;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _dbContext.UserAccounts.AnyAsync(cancellationToken))
        {
            return;
        }

        var admin = new UserAccount
        {
            Email = "admin@company.com",
            PasswordHash = _passwordService.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.UserAccounts.AddAsync(admin, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Default admin user created with email {Email}", admin.Email);
    }
}