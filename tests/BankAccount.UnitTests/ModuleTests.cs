using System.Threading.Tasks;
using BankAccount.Application.Entities;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Application;
using Xunit;

namespace BankAccount.UnitTests;

public class ModuleTests
{
    public static TheoryData<decimal> InvalidAmounts => new() { -0.01m, 0m, 0.001m, 10.005m, 1_000_000.01m };

    public static TheoryData<decimal> ValidAmounts => new() { 0.01m, 1.230m, 1_000_000m };

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public async Task InvalidAmountsLeaveBalanceUnchanged(decimal amount)
    {
        var repository = new MockAdapter(100m);
        var service = new TransactionService(repository, new CurrentUser(new Account.User(1, "password")));

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(await service.TakeMoney(amount));
        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(await service.ReplenishMoney(amount));
        Assert.Equal(100m, repository.BalanceAmount);
    }

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    public async Task ValidAmountsCanBeDepositedAndWithdrawn(decimal amount)
    {
        var repository = new MockAdapter(0m);
        var service = new TransactionService(repository, new CurrentUser(new Account.User(1, "password")));

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(await service.ReplenishMoney(amount));
        Assert.Equal(amount, repository.BalanceAmount);
        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(await service.TakeMoney(amount));
        Assert.Equal(0m, repository.BalanceAmount);
    }

    [Fact]
    public async Task MoneyOperationsPreserveFractionalBalances()
    {
        var repository = new MockAdapter(100.01m);
        var service = new TransactionService(
            repository,
            new CurrentUser(new Account.User(1, "password")));

        await service.ReplenishMoney(10.99m);
        Assert.Equal(111.00m, repository.BalanceAmount);

        await service.TakeMoney(0.50m);
        Assert.Equal(110.50m, repository.BalanceAmount);
    }

    [Fact]
    public async Task SuccessTakingMoney()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.TakeMoney(500);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(500, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task NotEnoughMoneyForTakingMoney()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.TakeMoney(1100);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.NegativeBalance>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task SuccessReplenishingMoney()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.ReplenishMoney(1100);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(2100, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidTakingAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.TakeMoney(0);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidReplenishingAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.ReplenishMoney(-1);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidAccountCreation()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(mockAdapter);

        BankAccount.Application.Repositories.TransactionResult result =
            await consolePort.CreateBankAccount(0, "password");

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
    }

    [Fact]
    public async Task RejectsInvalidLogin()
    {
        var loginService = new LoginService(new MockLoginAdapter());

        LoginResult result = await loginService.TryLogin(0, "password");

        Assert.IsType<LoginResult.InvalidInput>(result);
    }
}
