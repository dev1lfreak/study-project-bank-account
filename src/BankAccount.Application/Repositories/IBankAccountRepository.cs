namespace BankAccount.Application.Repositories;

public interface IBankAccountRepository
{
    Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string passwordHash,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetBalanceAsync(
        long accountId,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> WithdrawAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default);

    Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken = default);
}
