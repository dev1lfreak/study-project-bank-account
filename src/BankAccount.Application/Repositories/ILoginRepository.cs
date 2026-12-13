using BankAccount.Application.Services;

namespace BankAccount.Application.Repositories;

public interface ILoginRepository
{
    Task<LoginResult> TryLogin(
        long id,
        string password,
        CancellationToken cancellationToken = default);
}