using BankAccount.Application.Services;

namespace BankAccount.Application.Repositories;

public interface ILoginRepository
{
    Task<LoginResult> Login(
        long id,
        string password,
        CancellationToken cancellationToken = default);
}