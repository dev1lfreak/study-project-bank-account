namespace BankAccount.Application.Services.Abstractions;

public interface ILoginService
{
    Task<LoginResult> LoginAsync(
        long id,
        string password,
        CancellationToken cancellationToken = default);
}