using BankAccount.Application.Entities;

namespace BankAccount.Application.Repositories;

public abstract record TransactionResult
{
    private TransactionResult() { }

    public sealed record Success : TransactionResult;

    public sealed record AlreadyExists : TransactionResult;

    public sealed record InvalidInput : TransactionResult;

    public sealed record InsufficientFunds : TransactionResult;

    public sealed record Balance(decimal Amount) : TransactionResult;

    public sealed record TransactionHistory(IList<Transaction> Transactions) : TransactionResult;

    public sealed record MissingCurrentUser : TransactionResult;

    public sealed record AccountNotFound : TransactionResult;
}