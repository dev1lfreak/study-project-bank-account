using System.Threading.Tasks;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Application;
using Xunit;

namespace BankAccount.UnitTests;

public class AccountServiceTests
{
    [Theory]
    [InlineData(0, "password")]
    [InlineData(1, "short")]
    [InlineData(1, "      ")]
    public async Task InvalidInputSkipsPersistenceAsync(long id, string password)
    {
        var repository = new FakeBankAccountRepository(0);
        var service = new AccountService(repository, new PasswordHasher());

        Assert.IsType<TransactionResult.InvalidInput>(await service.CreateAccountAsync(id, password));
        Assert.Null(repository.CreatedPasswordHash);
    }

    [Fact]
    public async Task AccountCreationPersistsHashAsync()
    {
        var repository = new FakeBankAccountRepository(0);
        var hasher = new PasswordHasher();
        var service = new AccountService(repository, hasher);

        Assert.IsType<TransactionResult.Success>(await service.CreateAccountAsync(1, "password"));
        Assert.NotNull(repository.CreatedPasswordHash);
        Assert.True(hasher.VerifyPassword("password", repository.CreatedPasswordHash));
    }
}
