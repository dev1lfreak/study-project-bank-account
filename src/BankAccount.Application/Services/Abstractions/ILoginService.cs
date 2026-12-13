namespace BankAccount.Application.Services.Abstractions;

public interface ILoginService
{
    Task<LoginResult> TryLogin(
        long id,
        string password,
        CancellationToken cancellationToken = default);
}