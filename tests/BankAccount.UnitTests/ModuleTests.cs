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

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(await service.Withdraw(amount));
        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(await service.Deposit(amount));
        Assert.Equal(100m, repository.BalanceAmount);
    }

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    public async Task ValidAmountsCanBeDepositedAndWithdrawn(decimal amount)
    {
        var repository = new MockAdapter(0m);
        var service = new TransactionService(repository, new CurrentUser(new Account.User(1, "password")));

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(await service.Deposit(amount));
        Assert.Equal(amount, repository.BalanceAmount);
        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(await service.Withdraw(amount));
        Assert.Equal(0m, repository.BalanceAmount);
    }

    [Fact]
    public async Task MoneyOperationsPreserveFractionalBalances()
    {
        var repository = new MockAdapter(100.01m);
        var service = new TransactionService(
            repository,
            new CurrentUser(new Account.User(1, "password")));

        await service.Deposit(10.99m);
        Assert.Equal(111.00m, repository.BalanceAmount);

        await service.Withdraw(0.50m);
        Assert.Equal(110.50m, repository.BalanceAmount);
    }

    [Fact]
    public async Task SuccessfulWithdrawal()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.Withdraw(500);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(500, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task WithdrawalWithInsufficientFunds()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.Withdraw(1100);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InsufficientFunds>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task SuccessfulDeposit()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.Deposit(1100);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.Success>(result);
        Assert.Equal(2100, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidWithdrawalAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.Withdraw(0);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidDepositAmount()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(
            mockAdapter,
            new CurrentUser(new Account.User(0, "password")));

        BankAccount.Application.Repositories.TransactionResult result = await consolePort.Deposit(-1);

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
        Assert.Equal(1000, mockAdapter.BalanceAmount);
    }

    [Fact]
    public async Task RejectsInvalidAccountCreation()
    {
        var mockAdapter = new MockAdapter(1000);
        var consolePort = new TransactionService(mockAdapter);

        BankAccount.Application.Repositories.TransactionResult result =
            await consolePort.CreateAccount(0, "password");

        Assert.IsType<BankAccount.Application.Repositories.TransactionResult.InvalidInput>(result);
    }

    [Fact]
    public async Task RejectsInvalidLogin()
    {
        var loginService = new LoginService(new MockLoginAdapter());

        LoginResult result = await loginService.Login(0, "password");

        Assert.IsType<LoginResult.InvalidInput>(result);
    }
}
