namespace BankAccount.Infrastructure.Persistence;

// These values are persisted in transaction history and returned by the API.
internal static class OperationType
{
    public const string Withdrawal = "TakeMoney";
    public const string Deposit = "ReplenishMoney";
}
