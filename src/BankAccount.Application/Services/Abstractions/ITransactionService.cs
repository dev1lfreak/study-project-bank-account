using BankAccount.Application.Repositories;

namespace BankAccount.Application.Services.Abstractions;

public interface ITransactionService
{
    Task<TransactionResult> CreateAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalance(CancellationToken cancellationToken = default);

    Task<TransactionResult> Withdraw(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> Deposit(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactions(
        CancellationToken cancellationToken = default);
}