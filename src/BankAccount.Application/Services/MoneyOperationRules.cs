namespace BankAccount.Application.Services;

public static class MoneyOperationRules
{
    public static bool IsValidAmount(decimal amount) =>
        amount is >= 0.01m and <= 1_000_000m && decimal.Round(amount, 2) == amount;
}
