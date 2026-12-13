using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Services.Application;

public class TransactionService : ITransactionService
{
    private readonly IBankAccountRepository _repository;
    private readonly ICurrentUser? _user;

    public TransactionService(IBankAccountRepository repository, ICurrentUser user)
    {
        _repository = repository;
        _user = user;
    }

    public TransactionService(IBankAccountRepository repository)
    {
        _repository = repository;
        _user = null;
    }

    public Task<TransactionResult> CreateAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InvalidInput());
        }

        Task<TransactionResult> result = _repository.CreateAccount(
            bankAccountId,
            password,
            cancellationToken);
        return result;
    }

    public async Task<TransactionResult> GetBalance(
        CancellationToken cancellationToken = default)
    {
        if (_user != null)
        {
            return await _repository.GetBalance(_user, cancellationToken);
        }

        return new TransactionResult.MissingCurrentUser();
    }

    public async Task<TransactionResult> Withdraw(
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (_user == null)
        {
            return new TransactionResult.MissingCurrentUser();
        }

        TransactionResult balanceResult = await _repository.GetBalance(_user, cancellationToken);
        if (balanceResult is not TransactionResult.Balance balance)
        {
            return balanceResult;
        }

        if (balance.Amount < amount)
        {
            return new TransactionResult.InsufficientFunds();
        }

        return await _repository.Withdraw(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> Deposit(
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (_user == null)
        {
            return new TransactionResult.MissingCurrentUser();
        }

        return await _repository.Deposit(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> GetTransactions(
        CancellationToken cancellationToken = default)
    {
        if (_user == null)
        {
            return new TransactionResult.MissingCurrentUser();
        }

        return await _repository.GetTransactions(_user, cancellationToken);
    }
}
