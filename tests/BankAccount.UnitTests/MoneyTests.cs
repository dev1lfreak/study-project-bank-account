using System;
using BankAccount.Application.Domain.ValueObjects;
using Xunit;

namespace BankAccount.UnitTests;

public class MoneyTests
{
    [Fact]
    public void BalanceCanBeZeroOrExceedOperationLimit()
    {
        Assert.Equal(0m, Money.FromBalance(0m).Amount);
        Assert.Equal(1_000_000.01m, Money.FromBalance(1_000_000.01m).Amount);
        Assert.False(Money.TryCreateOperation(0m, out _));
        Assert.False(Money.TryCreateOperation(1_000_000.01m, out _));
    }

    [Fact]
    public void BalanceRejectsNegativeAmountsAndFractionsOfACent()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.FromBalance(-1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.FromBalance(1.001m));
    }

    [Fact]
    public void EqualAmountsHaveValueEquality()
    {
        Assert.True(Money.TryCreateOperation(12.30m, out Money? money));
        Assert.Equal(Money.FromBalance(12.3m), money);
    }
}
