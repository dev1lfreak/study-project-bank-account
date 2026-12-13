using System.ComponentModel.DataAnnotations;
using BankAccount.Api.Dtos;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Application.Services.Application;

namespace BankAccount.Api.Services;

public sealed class BankApiService(
    AccountService accountService,
    ILoginService loginService,
    ITransactionService transactionService) : IBankApiService
{
    public Task<TransactionResult> CreateAccountAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return accountService.CreateAccountAsync(
            request.Id,
            request.Password,
            cancellationToken);
    }

    public Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return loginService.LoginAsync(
            request.Id,
            request.Password,
            cancellationToken);
    }

    public Task<TransactionResult> GetBalanceAsync(
        long accountId,
        CancellationToken cancellationToken)
    {
        return transactionService.GetBalanceAsync(accountId, cancellationToken);
    }

    public Task<TransactionResult> WithdrawAsync(
        long accountId,
        MoneyOperationRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return transactionService.WithdrawAsync(
            accountId,
            request.Amount,
            cancellationToken);
    }

    public Task<TransactionResult> DepositAsync(
        long accountId,
        MoneyOperationRequest request,
        CancellationToken cancellationToken)
    {
        Validate(request);
        return transactionService.DepositAsync(
            accountId,
            request.Amount,
            cancellationToken);
    }

    public Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken)
    {
        return transactionService.GetTransactionsAsync(accountId, cancellationToken);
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
