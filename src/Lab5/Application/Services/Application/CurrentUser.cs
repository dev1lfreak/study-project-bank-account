using Application.Entities;
using Application.Services.Abstractions;

namespace Application.Services.Application;

public class CurrentUser : ICurrentUser
{
    public CurrentUser(Account.User id)
    {
        User = id;
    }

    public Account.User? User { get; set; }
}