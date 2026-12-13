using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Services.Application;

public sealed class AccountService(IBankAccountRepository repository, IPasswordHasher passwordHasher)
{
    public const int MinimumPasswordLength = 6;
    public const int MaximumPasswordLength = 128;

    public Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId <= 0 || string.IsNullOrWhiteSpace(password)
            || password.Length is < MinimumPasswordLength or > MaximumPasswordLength)
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InvalidInput());
        }

        return repository.CreateAccountAsync(bankAccountId, passwordHasher.HashPassword(password), cancellationToken);
    }
}
