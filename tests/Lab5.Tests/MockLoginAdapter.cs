using System.Threading;
using System.Threading.Tasks;
using Application.Repositories;
using Application.Services;

namespace Lab5.Tests;

public sealed class MockLoginAdapter : ILoginRepository
{
    public Task<LoginResult> TryLogin(
        long id,
        string password,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<LoginResult>(new LoginResult.Success());
    }
}
