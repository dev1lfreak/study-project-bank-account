namespace BankAccount.Application.Entities;

public abstract record Account
{
    private Account() { }

    public sealed record User(long Id, string Password) : Account;

    public sealed record Admin(string Password) : Account;
}