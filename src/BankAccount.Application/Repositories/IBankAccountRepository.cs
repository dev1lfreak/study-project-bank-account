using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Repositories;

public interface IBankAccountRepository
{
    Task<TransactionResult> CreateAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalance(
        ICurrentUser user,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> Withdraw(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> Deposit(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactions(
        ICurrentUser user,
        CancellationToken cancellationToken = default);
}