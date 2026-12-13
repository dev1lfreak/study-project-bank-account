using System.Threading;
using System.Threading.Tasks;
using Application.Repositories;
using Application.Services.Abstractions;

namespace Lab5.Tests;

public class MockAdapter : IBankAccountRepository
{
    public int BalanceAmount { get; private set; }

    public MockAdapter(int balance)
    {
        BalanceAmount = balance;
    }

    public Task<TransactionResult> CreateBankAccount(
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

    public Task<TransactionResult> TakeMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount -= (int)amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> ReplenishMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += (int)amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetOperationHistory(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}