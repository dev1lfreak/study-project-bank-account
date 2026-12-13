using BankAccount.Application.Entities;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Infrastructure.ConnectDataBase;
using BankAccount.Infrastructure.ConnectDataBase.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace BankAccount.Infrastructure.PostgreSqlRepositories;

public class PostgreBankAccountRepository : IBankAccountRepository
{
    private readonly string _connectionString;
    private readonly IPasswordHasher _passwordHasher;

    public PostgreBankAccountRepository(
        string connectionString,
        IPasswordHasher passwordHasher)
    {
        _connectionString = connectionString;
        _passwordHasher = passwordHasher;
    }

    public async Task<TransactionResult> CreateBankAccount(
        long bankAccountId,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (bankAccountId <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return new TransactionResult.InvalidInput();
        }

        await using BankDbContext context = CreateContext();
        context.BankAccounts.Add(new BankAccountEntity
        {
            Id = bankAccountId,
            PasswordHash = _passwordHasher.HashPassword(password),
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

    public async Task<TransactionResult> GetBalance(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        if (user.User is null)
        {
            return new TransactionResult.NotEntered();
        }

        await using BankDbContext context = CreateContext();
        decimal? balance = await context.BankAccounts
            .AsNoTracking()
            .Where(account => account.Id == user.User.Id)
            .Select(account => (decimal?)account.Balance)
            .SingleOrDefaultAsync(cancellationToken);

        return balance is null
            ? new TransactionResult.NotEntered()
            : new TransactionResult.Balance(balance.Value);
    }

    public async Task<TransactionResult> TakeMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (user.User is null)
        {
            return new TransactionResult.NotEntered();
        }

        await using BankDbContext context = CreateContext();
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        int updated = await context.BankAccounts
            .Where(account =>
                account.Id == user.User.Id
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
                .AnyAsync(account => account.Id == user.User.Id, cancellationToken);

            return accountExists
                ? new TransactionResult.NegativeBalance()
                : new TransactionResult.NotEntered();
        }

        context.Transactions.Add(CreateTransaction(user.User.Id, nameof(OperationType.TakeMoney), amount));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TransactionResult.Success();
    }

    public async Task<TransactionResult> ReplenishMoney(
        ICurrentUser user,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        if (!MoneyOperationRules.IsValidAmount(amount))
        {
            return new TransactionResult.InvalidInput();
        }

        if (user.User is null)
        {
            return new TransactionResult.NotEntered();
        }

        await using BankDbContext context = CreateContext();
        await using IDbContextTransaction transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        int updated = await context.BankAccounts
            .Where(account => account.Id == user.User.Id)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    account => account.Balance,
                    account => account.Balance + amount),
                cancellationToken);

        if (updated == 0)
        {
            return new TransactionResult.NotEntered();
        }

        context.Transactions.Add(CreateTransaction(user.User.Id, nameof(OperationType.ReplenishMoney), amount));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new TransactionResult.Success();
    }

    public async Task<TransactionResult> GetOperationHistory(
        ICurrentUser user,
        CancellationToken cancellationToken = default)
    {
        if (user.User is null)
        {
            return new TransactionResult.NotEntered();
        }

        await using BankDbContext context = CreateContext();
        List<TransactionEntity> entities = await context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.BankAccountId == user.User.Id)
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

    private BankDbContext CreateContext()
    {
        return BankDbContextFactory.Create(_connectionString);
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
