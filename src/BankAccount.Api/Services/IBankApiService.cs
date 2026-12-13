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
        LoginRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> WithdrawAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> DepositAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> GetTransactionsAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}
