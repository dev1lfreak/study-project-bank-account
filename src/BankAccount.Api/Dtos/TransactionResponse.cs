namespace BankAccount.Api.Dtos;

/// <summary>Single account transaction.</summary>
public sealed record TransactionResponse(
    long AccountId,
    string Operation,
    decimal Amount,
    DateTimeOffset CreatedAt);
