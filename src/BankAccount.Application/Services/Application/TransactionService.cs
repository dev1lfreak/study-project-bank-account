using BankAccount.Application.Domain.ValueObjects;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Services.Application;

public sealed class TransactionService(IBankAccountRepository repository) : ITransactionService
{
    public Task<TransactionResult> GetBalanceAsync(long accountId, CancellationToken cancellationToken = default) =>
        repository.GetBalanceAsync(accountId, cancellationToken);

    public async Task<TransactionResult> WithdrawAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!Money.TryCreateOperation(amount, out Money? money))
        {
            return new TransactionResult.InvalidInput();
        }

        return await repository.WithdrawAsync(accountId, money, cancellationToken);
    }

    public async Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!Money.TryCreateOperation(amount, out Money? money))
        {
            return new TransactionResult.InvalidInput();
        }

        return await repository.DepositAsync(accountId, money, cancellationToken);
    }

    public Task<TransactionResult> GetTransactionsAsync(long accountId, CancellationToken cancellationToken = default) =>
        repository.GetTransactionsAsync(accountId, cancellationToken);
}
