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
        return Task.FromResult<TransactionResult>(new TransactionResult.Balance(BalanceAmount));
    }

    public Task<TransactionResult> WithdrawAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (BalanceAmount < amount)
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InsufficientFunds());
        }

        BalanceAmount -= amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}
