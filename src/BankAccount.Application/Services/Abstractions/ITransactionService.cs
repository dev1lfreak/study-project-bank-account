using BankAccount.Application.Repositories;

namespace BankAccount.Application.Services.Abstractions;

public interface ITransactionService
{
    Task<TransactionResult> GetBalanceAsync(long accountId, CancellationToken cancellationToken = default);

    Task<TransactionResult> WithdrawAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken = default);
}
