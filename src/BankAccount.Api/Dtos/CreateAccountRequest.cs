using BankAccount.Application.Services.Application;
using System.ComponentModel.DataAnnotations;

namespace BankAccount.Api.Dtos;

/// <summary>Payload for creating a bank account.</summary>
public sealed record CreateAccountRequest
{
    [Range(1, long.MaxValue)]
    public long Id { get; init; }

    [Required, MinLength(AccountService.MinimumPasswordLength), MaxLength(AccountService.MaximumPasswordLength)]
    public string Password { get; init; } = string.Empty;
}
