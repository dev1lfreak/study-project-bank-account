using System.Threading;
using System.Threading.Tasks;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.UnitTests;

public class MockAdapter : IBankAccountRepository
{
    public decimal BalanceAmount { get; private set; }

    public MockAdapter(decimal balance)
    {
        BalanceAmount = balance;
    }

    public Task<TransactionResult> CreateAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetBalance(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.Balance(BalanceAmount));
    }

    public Task<TransactionResult> Withdraw(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount -= amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> Deposit(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetTransactions(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}
