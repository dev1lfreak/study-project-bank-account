using Api.Dtos;
using Application.Repositories;
using Application.Services;

namespace Api.Services;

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

    Task<TransactionResult> TakeMoneyAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> ReplenishMoneyAsync(
        MoneyOperationRequest request,
        CancellationToken cancellationToken);

    Task<TransactionResult> GetHistoryAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}
