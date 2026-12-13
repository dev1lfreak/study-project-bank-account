using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Infrastructure.ConnectDataBase;
using Microsoft.EntityFrameworkCore;

namespace BankAccount.Infrastructure.PostgreSqlRepositories;

public class PostgreLoginRepository : ILoginRepository
{
    private readonly string _connectionString;
    private readonly IPasswordHasher _passwordHasher;

    public PostgreLoginRepository(
        string connectionString,
        IPasswordHasher passwordHasher)
    {
        _connectionString = connectionString;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResult> TryLogin(
        long id,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return new LoginResult.InvalidInput();
        }

        await using BankDbContext context = BankDbContextFactory.Create(_connectionString);
        string? passwordHash = await context.BankAccounts
            .AsNoTracking()
            .Where(account => account.Id == id)
            .Select(account => account.PasswordHash)
            .SingleOrDefaultAsync(cancellationToken);

        if (passwordHash is null
            || _passwordHasher.VerifyPassword(password, passwordHash) is false)
        {
            return new LoginResult.LoginError();
        }

        return new LoginResult.Success();
    }
}