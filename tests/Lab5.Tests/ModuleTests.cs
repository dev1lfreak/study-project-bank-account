using System.Threading.Tasks;
using Application.Entities;
using Application.Services;
using Application.Services.Application;
using Xunit;

namespace Lab5.Tests;

public class ModuleTests
{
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

        Application.Repositories.TransactionResult result = await consolePort.TakeMoney(500);

        Assert.IsType<Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(500, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task NotEnoughMoneyForTakingMoney()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        Application.Repositories.TransactionResult result = await consolePort.TakeMoney(1100);

        Assert.IsType<Application.Repositories.TransactionResult.NegativeBalance>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task SuccessReplenishingMoney()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        Application.Repositories.TransactionResult result = await consolePort.ReplenishMoney(1100);

        Assert.IsType<Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(2100, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidTakingAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        Application.Repositories.TransactionResult result = await consolePort.TakeMoney(0);

        Assert.IsType<Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidReplenishingAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        Application.Repositories.TransactionResult result = await consolePort.ReplenishMoney(-1);

        Assert.IsType<Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidAccountCreation()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(mockAdapter);

        Application.Repositories.TransactionResult result =
            await consolePort.CreateBankAccount(0, "password");

        Assert.IsType<Application.Repositories.TransactionResult.InvalidInput>(result);
    }

    [Fact]
    public async Task RejectsInvalidLogin()
    {
        var loginService = new LoginService(new MockLoginAdapter());

        LoginResult result = await loginService.TryLogin(0, "password");

        Assert.IsType<LoginResult.InvalidInput>(result);
    }
}
