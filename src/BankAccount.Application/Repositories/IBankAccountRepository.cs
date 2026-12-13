using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Repositories;

public interface IBankAccountRepository
{
    Task<TransactionResult> CreateBankAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalance(
        ICurrentUser user,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> TakeMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> ReplenishMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetOperationHistory(
        ICurrentUser user,
        CancellationToken cancellationToken = default);
}