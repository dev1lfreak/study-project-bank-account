namespace BankAccount.Application.Entities;

public abstract record OperationType
{
    private OperationType() { }

    public sealed record TakeMoney : OperationType;

    public sealed record ReplenishMoney : OperationType;
}