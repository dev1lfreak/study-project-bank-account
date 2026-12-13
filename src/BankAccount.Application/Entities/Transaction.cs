namespace BankAccount.Application.Entities;

public record Transaction(long Id, string Operation, decimal Balance, DateTime Date);