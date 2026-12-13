using BankAccount.Application.Domain.ValueObjects;
using System.Threading;
using System.Threading.Tasks;
using BankAccount.Application.Repositories;

namespace BankAccount.UnitTests;

public class FakeBankAccountRepository : IBankAccountRepository
{
    public string? CreatedPasswordHash { get; private set; }

    public int BalanceReadCount { get; private set; }

    public decimal BalanceAmount { get; private set; }

    public FakeBankAccountRepository(decimal balance)
    {
        BalanceAmount = balance;
    }

    public Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        CreatedPasswordHash = passwordHash;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetBalanceAsync(
        long accountId,
        CancellationToken cancellationToken = default)
    {
        BalanceReadCount++;
        return Task.FromResult<TransactionResult>(new TransactionResult.Balance(Money.FromBalance(BalanceAmount)));
    }

    public Task<TransactionResult> WithdrawAsync(
        long accountId,
        Money money,
        CancellationToken cancellationToken = default)
    {
        if (BalanceAmount < money.Amount)
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InsufficientFunds());
        }

        BalanceAmount -= money.Amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> DepositAsync(
        long accountId,
        Money money,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += money.Amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}
