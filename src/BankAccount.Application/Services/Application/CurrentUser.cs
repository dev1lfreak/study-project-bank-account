using BankAccount.Application.Entities;
using BankAccount.Application.Services.Abstractions;

namespace BankAccount.Application.Services.Application;

public class CurrentUser : ICurrentUser
{
    public CurrentUser(Account.User id)
    {
        User = id;
    }

    public Account.User? User { get; set; }
}