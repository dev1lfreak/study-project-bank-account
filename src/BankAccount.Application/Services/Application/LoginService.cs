using BankAccount.Application.Repositories;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Services.Application;

public class LoginService : ILoginService
{
    private readonly ILoginRepository _repository;

    public LoginService(ILoginRepository repository)
    {
        _repository = repository;
    }

    public Task<LoginResult> LoginAsync(
        long id,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(password))
        {
            return Task.FromResult<LoginResult>(new LoginResult.InvalidInput());
        }

        return _repository.LoginAsync(id, password, cancellationToken);
    }
}