using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BankAccount.Infrastructure.Repositories;

public sealed class LoginRepository(BankDbContext context, IPasswordHasher passwordHasher) : ILoginRepository
{
    public async Task<LoginResult> LoginAsync(
        long id,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return new LoginResult.InvalidInput();
        }

        string? passwordHash = await context.BankAccounts
            .AsNoTracking()
            .Where(account => account.Id == id)
            .Select(account => account.PasswordHash)
            .SingleOrDefaultAsync(cancellationToken);

        if (passwordHash is null
            || passwordHasher.VerifyPassword(password, passwordHash) is false)
        {
            return new LoginResult.LoginError();
        }

        return new LoginResult.Success();
    }
}
