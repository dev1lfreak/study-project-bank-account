using System.Threading.Tasks;
using BankAccount.Application.Entities;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Application;
using Xunit;

namespace BankAccount.UnitTests;

public class TransactionServiceTests
{
    public static TheoryData<decimal> InvalidAmounts => new() { -0.01m, 0m, 0.001m, 10.005m, 1_000_000.01m };

    public static TheoryData<decimal> ValidAmounts => new() { 0.01m, 1.230m, 1_000_000m };

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public async Task InvalidAmountsLeaveBalanceUnchangedAsync(decimal amount)
    {
        var repository = new FakeBankAccountRepository(100m);
        var service = CreateService(repository);

        Assert.IsType<TransactionResult.InvalidInput>(await service.WithdrawAsync(amount));
        Assert.IsType<TransactionResult.InvalidInput>(await service.DepositAsync(amount));
        Assert.Equal(100m, repository.BalanceAmount);
    }

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    public async Task ValidAmountsCanBeDepositedAndWithdrawnAsync(decimal amount)
    {
        var repository = new FakeBankAccountRepository(0m);
        var service = CreateService(repository);

        Assert.IsType<TransactionResult.Success>(await service.DepositAsync(amount));
        Assert.Equal(amount, repository.BalanceAmount);
        Assert.IsType<TransactionResult.Success>(await service.WithdrawAsync(amount));
        Assert.Equal(0m, repository.BalanceAmount);
    }

    [Fact]
    public async Task MoneyOperationsPreserveFractionalBalancesAsync()
    {
        var repository = new FakeBankAccountRepository(100.01m);
        var service = CreateService(repository);

        await service.DepositAsync(10.99m);
        Assert.Equal(111.00m, repository.BalanceAmount);

        await service.WithdrawAsync(0.50m);
        Assert.Equal(110.50m, repository.BalanceAmount);
    }

    [Fact]
    public async Task SuccessfulWithdrawalAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = CreateService(repository);

        TransactionResult result = await service.WithdrawAsync(500);

        Assert.IsType<TransactionResult.Success>(result);
        Assert.Equal(500, repository.BalanceAmount);
    }

    [Fact]
    public async Task WithdrawalWithInsufficientFundsAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = CreateService(repository);

        TransactionResult result = await service.WithdrawAsync(1100);

        Assert.IsType<TransactionResult.InsufficientFunds>(result);
        Assert.Equal(1000, repository.BalanceAmount);
    }

    [Fact]
    public async Task SuccessfulDepositAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = CreateService(repository);

        TransactionResult result = await service.DepositAsync(1100);

        Assert.IsType<TransactionResult.Success>(result);
        Assert.Equal(2100, repository.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidWithdrawalAmountAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = CreateService(repository);

        TransactionResult result = await service.WithdrawAsync(0);

        Assert.IsType<TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, repository.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidDepositAmountAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = CreateService(repository);

        TransactionResult result = await service.DepositAsync(-1);

        Assert.IsType<TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, repository.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidAccountCreationAsync()
    {
        var repository = new FakeBankAccountRepository(1000);
        var service = new TransactionService(repository);

        TransactionResult result =
            await service.CreateAccountAsync(0, "password");

        Assert.IsType<TransactionResult.InvalidInput>(result);
    }

    private static TransactionService CreateService(FakeBankAccountRepository repository) =>
        new(repository, new CurrentUser(new Account.User(1, "password")));
}
