using BankAccount.Application.Repositories;

namespace BankAccount.Application.Services.Abstractions;

public interface ITransactionService
{
    Task<TransactionResult> CreateBankAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalance(CancellationToken cancellationToken = default);

    Task<TransactionResult> TakeMoney(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> ReplenishMoney(
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetOperationHistory(
        CancellationToken cancellationToken = default);
}