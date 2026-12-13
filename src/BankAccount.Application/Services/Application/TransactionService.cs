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

    public Task<TransactionResult> CreateBankAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InvalidInput());
        }

        Task<TransactionResult> result = _repository.CreateBankAccount(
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

        return new TransactionResult.NotEntered();
    }

    public async Task<TransactionResult> TakeMoney(
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (_user == null)
        {
            return new TransactionResult.NotEntered();
        }

        TransactionResult balanceResult = await _repository.GetBalance(_user, cancellationToken);
        if (balanceResult is not TransactionResult.Balance balance)
        {
            return balanceResult;
        }

        if (balance.Amount < amount)
        {
            return new TransactionResult.NegativeBalance();
        }

        return await _repository.TakeMoney(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> ReplenishMoney(
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (_user == null)
        {
            return new TransactionResult.NotEntered();
        }

        return await _repository.ReplenishMoney(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> GetOperationHistory(
        CancellationToken cancellationToken = default)
    {
        if (_user == null)
        {
            return new TransactionResult.NotEntered();
        }

        return await _repository.GetOperationHistory(_user, cancellationToken);
    }
}
