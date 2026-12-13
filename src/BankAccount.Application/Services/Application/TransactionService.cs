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
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        TransactionResult balanceResult = await repository.GetBalanceAsync(accountId, cancellationToken);
        if (balanceResult is not TransactionResult.Balance balance)
        {
            return balanceResult;
        }

        if (balance.Amount < amount)
        {
            return new TransactionResult.InsufficientFunds();
        }

        return await repository.WithdrawAsync(accountId, amount, cancellationToken);
    }

    public async Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        return await repository.DepositAsync(accountId, amount, cancellationToken);
    }

    public Task<TransactionResult> GetTransactionsAsync(long accountId, CancellationToken cancellationToken = default) =>
        repository.GetTransactionsAsync(accountId, cancellationToken);
}
