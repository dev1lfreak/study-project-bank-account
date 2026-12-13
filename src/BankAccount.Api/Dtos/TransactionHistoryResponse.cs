namespace BankAccount.Api.Dtos;

/// <summary>Bank account transaction history.</summary>
public sealed record TransactionHistoryResponse(IReadOnlyList<TransactionResponse> Transactions);
