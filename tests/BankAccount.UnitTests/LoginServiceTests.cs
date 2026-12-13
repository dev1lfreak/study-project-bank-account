using System.Threading.Tasks;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Application;
using Xunit;

namespace BankAccount.UnitTests;

public class LoginServiceTests
{
    [Fact]
    public async Task RejectsInvalidLoginAsync()
    {
        var loginService = new LoginService(new FakeLoginRepository());

        LoginResult result = await loginService.LoginAsync(0, "password");

        Assert.IsType<LoginResult.InvalidInput>(result);
    }
}
