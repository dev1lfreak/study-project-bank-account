using Application.Entities;

namespace Application.Services.Abstractions;

public interface ICurrentUser
{
    Account.User? User { get; set; }
}