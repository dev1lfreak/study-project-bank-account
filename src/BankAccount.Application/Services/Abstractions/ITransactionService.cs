using BankAccount.Application.Repositories;

namespace BankAccount.Application.Services.Abstractions;

public interface ITransactionService
{
    Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalanceAsync(CancellationToken cancellationToken = default);

    Task<TransactionResult> WithdrawAsync(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> DepositAsync(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactionsAsync(
        CancellationToken cancellationToken = default);
}