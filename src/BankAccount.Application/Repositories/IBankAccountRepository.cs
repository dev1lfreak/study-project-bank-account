using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Repositories;

public interface IBankAccountRepository
{
    Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string passwordHash,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalanceAsync(
        ICurrentUser user,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> WithdrawAsync(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> DepositAsync(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactionsAsync(
        ICurrentUser user,
        CancellationToken cancellationToken = default);
}
