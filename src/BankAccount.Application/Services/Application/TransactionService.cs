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

    public Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return Task.FromResult<TransactionResult>(new TransactionResult.InvalidInput());
        }

        Task<TransactionResult> result = _repository.CreateAccountAsync(
            bankAccountId,
            password,
            cancellationToken);
        return result;
    }

    public async Task<TransactionResult> GetBalanceAsync(
        CancellationToken cancellationToken = default)
    {
        if (_user != null)
        {
            return await _repository.GetBalanceAsync(_user, cancellationToken);
        }

        return new TransactionResult.MissingCurrentUser();
    }

    public async Task<TransactionResult> WithdrawAsync(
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

        TransactionResult balanceResult = await _repository.GetBalanceAsync(_user, cancellationToken);
        if (balanceResult is not TransactionResult.Balance balance)
        {
            return balanceResult;
        }

        if (balance.Amount < amount)
        {
            return new TransactionResult.InsufficientFunds();
        }

        return await _repository.WithdrawAsync(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> DepositAsync(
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

        return await _repository.DepositAsync(_user, amount, cancellationToken);
    }

    public async Task<TransactionResult> GetTransactionsAsync(
        CancellationToken cancellationToken = default)
    {
        if (_user == null)
        {
            return new TransactionResult.MissingCurrentUser();
        }

        return await _repository.GetTransactionsAsync(_user, cancellationToken);
    }
}
