using BankAccount.Application.Entities;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Infrastructure.Persistence;
using BankAccount.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace BankAccount.Infrastructure.Repositories;

public sealed class BankAccountRepository(BankDbContext context) : IBankAccountRepository
{
    public async Task<TransactionResult> CreateAccountAsync(
        long bankAccountId,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        context.BankAccounts.Add(new BankAccountEntity
        {
            Id = bankAccountId,
            PasswordHash = passwordHash,
            Balance = 0,
        });

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
            })
        {
            return new TransactionResult.AlreadyExists();
        }

        return new TransactionResult.Success();
    }

    public async Task<TransactionResult> GetBalanceAsync(
        long accountId,
        CancellationToken cancellationToken = default)
    {
        decimal? balance = await context.BankAccounts
            .AsNoTracking()
            .Where(account => account.Id == accountId)
            .Select(account => (decimal?)account.Balance)
            .SingleOrDefaultAsync(cancellationToken);

        return balance is null
            ? new TransactionResult.AccountNotFound()
            : new TransactionResult.Balance(balance.Value);
    }

    public async Task<TransactionResult> WithdrawAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        int updated = await context.BankAccounts
            .Where(account =>
                account.Id == accountId
                && account.Balance >= amount)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    account => account.Balance,
                    account => account.Balance - amount),
                cancellationToken);

        if (updated == 0)
        {
            bool accountExists = await context.BankAccounts
                .AsNoTracking()
                .AnyAsync(account => account.Id == accountId, cancellationToken);

            return accountExists
                ? new TransactionResult.InsufficientFunds()
                : new TransactionResult.AccountNotFound();
        }

        context.Transactions.Add(CreateTransaction(accountId, OperationType.Withdrawal, amount));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TransactionResult.Success();
    }

    public async Task<TransactionResult> DepositAsync(
        long accountId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        int updated = await context.BankAccounts
            .Where(account => account.Id == accountId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    account => account.Balance,
                    account => account.Balance + amount),
                cancellationToken);

        if (updated == 0)
        {
            return new TransactionResult.AccountNotFound();
        }

        context.Transactions.Add(CreateTransaction(accountId, OperationType.Deposit, amount));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TransactionResult.Success();
    }

    public async Task<TransactionResult> GetTransactionsAsync(
        long accountId,
        CancellationToken cancellationToken = default)
    {
        List<TransactionEntity> entities = await context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.BankAccountId == accountId)
            .OrderBy(transaction => transaction.CreatedAt)
            .ToListAsync(cancellationToken);

        IList<Transaction> operations = entities
            .Select(transaction => new Transaction(
                transaction.BankAccountId,
                transaction.OperationType,
                transaction.Amount,
                transaction.CreatedAt))
            .ToList();

        return new TransactionResult.TransactionHistory(operations);
    }

    private static TransactionEntity CreateTransaction(long accountId, string operationType, decimal amount)
    {
        return new TransactionEntity
        {
            BankAccountId = accountId,
            OperationType = operationType,
            Amount = amount,
            CreatedAt = DateTime.UtcNow,
        };
    }
}
