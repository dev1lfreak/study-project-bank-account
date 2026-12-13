using BankAccount.Application.Entities;

namespace BankAccount.Application.Services.Abstractions;

public interface ICurrentUser
{
    Account.User? User { get; set; }
}