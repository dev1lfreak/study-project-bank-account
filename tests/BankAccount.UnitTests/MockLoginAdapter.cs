using System.Threading;
using System.Threading.Tasks;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;

namespace BankAccount.UnitTests;

public sealed class MockLoginAdapter : ILoginRepository
{
    public Task<LoginResult> LoginAsync(
        long id,
        string password,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<LoginResult>(new LoginResult.Success());
    }
}
