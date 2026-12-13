namespace BankAccount.Application.Services;

public abstract record LoginResult
{
    private LoginResult() { }

    public sealed record Success() : LoginResult;

    public sealed record LoginError() : LoginResult;

    public sealed record InvalidInput() : LoginResult;
}