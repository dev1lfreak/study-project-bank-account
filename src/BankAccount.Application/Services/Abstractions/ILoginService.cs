namespace BankAccount.Application.Services.Abstractions;

public interface ILoginService
{
    Task<LoginResult> Login(
        long id,
        string password,
        CancellationToken cancellationToken = default);
}