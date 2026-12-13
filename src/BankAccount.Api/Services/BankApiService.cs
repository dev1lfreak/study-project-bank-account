using System.ComponentModel.DataAnnotations;
using BankAccount.Api.Dtos;
using BankAccount.Application.Entities;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Application;

namespace BankAccount.Api.Services;

public sealed class BankApiService : IBankApiService
{
    private readonly IBankAccountRepository _bankAccountRepository;
    private readonly AccountService _accountService;
    private readonly ILoginRepository _loginRepository;

    public BankApiService(
        IBankAccountRepository bankAccountRepository,
        ILoginRepository loginRepository,
        AccountService accountService)
    {
        _bankAccountRepository = bankAccountRepository;
        _loginRepository = loginRepository;
        _accountService = accountService;
    }

    public Task<TransactionResult> CreateAccountAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return _accountService.CreateAccountAsync(
            request.Id,
            request.Password,
            cancellationToken);
    }

    public Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        var loginService = new LoginService(_loginRepository);
        return loginService.LoginAsync(
            request.Id,
            request.Password,
            cancellationToken);
    }

    public Task<TransactionResult> GetBalanceAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return CreateTransactionService(request).GetBalanceAsync(cancellationToken);
    }

    public Task<TransactionResult> WithdrawAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return CreateTransactionService(request).WithdrawAsync(
            request.Amount,
            cancellationToken);
    }

    public Task<TransactionResult> DepositAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return CreateTransactionService(request).DepositAsync(
            request.Amount,
            cancellationToken);
    }

    public Task<TransactionResult> GetTransactionsAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return CreateTransactionService(request).GetTransactionsAsync(cancellationToken);
    }

    private TransactionService CreateTransactionService(LoginRequest request)
    {
        var currentUser = new CurrentUser(new Account.User(request.Id, request.Password));
        return new TransactionService(_bankAccountRepository, currentUser);
    }

    private TransactionService CreateTransactionService(MoneyOperationRequest request)
    {
        var currentUser = new CurrentUser(new Account.User(request.Id, request.Password));
        return new TransactionService(_bankAccountRepository, currentUser);
    }

    private static void Validate(object request)
    {
        var validationResults = new List<ValidationResult>();
        bool valid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            validationResults,
            validateAllProperties: true);

        if (valid is false)
        {
            throw new RequestValidationException(validationResults);
        }
    }
}
