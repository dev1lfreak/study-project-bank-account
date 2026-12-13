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
        BalanceAmount -= amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> ReplenishMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        BalanceAmount += amount;
        return Task.FromResult<TransactionResult>(new TransactionResult.Success());
    }

    public Task<TransactionResult> GetOperationHistory(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<TransactionResult>(new TransactionResult.TransactionHistory([]));
    }
}
