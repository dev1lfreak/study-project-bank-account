using BankAccount.Api.Dtos;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;

namespace BankAccount.Api.Services;

public interface IBankApiService
{
    Task<TransactionResult> CreateAccountAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken);

    Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> GetBalanceAsync(
        long accountId,
        CancellationToken cancellationToken);

    Task<TransactionResult> WithdrawAsync(
        long accountId,
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> DepositAsync(
        long accountId,
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken);
}
