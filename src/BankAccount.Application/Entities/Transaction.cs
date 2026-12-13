namespace BankAccount.Application.Entities;

public record Transaction(long AccountId, string Operation, decimal Amount, DateTime CreatedAt);