using System.Threading;
using System.Threading.Tasks;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.UnitTests;

public class FakeBankAccountRepository : IBankAccountRepository
{
    public string? CreatedPasswordHash { get; private set; }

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
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.Balance(BalanceAmount));
    }

    public Task<TransactionResult> WithdrawAsync(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount -= amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> DepositAsync(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetTransactionsAsync(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}
