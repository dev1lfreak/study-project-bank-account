using System.Diagnostics.CodeAnalysis;

namespace BankAccount.Application.Domain.ValueObjects;

public sealed record Money
{
    private Money(decimal amount)
    {
        Amount = amount;
    }

    public decimal Amount { get; }

    public static Money FromBalance(decimal amount)
    {
        if (amount < 0 || !HasValidPrecision(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        return new Money(amount);
    }

    public static bool TryCreateOperation(decimal amount, [NotNullWhen(true)] out Money? money)
    {
        money = amount is >= 0.01m and <= 1_000_000m && HasValidPrecision(amount)
            ? new Money(amount)
            : null;
        return money is not null;
    }

    private static bool HasValidPrecision(decimal amount) => decimal.Round(amount, 2) == amount;
}
