using System.ComponentModel.DataAnnotations;

namespace BankAccount.Api.Dtos;

/// <summary>Payload for creating a bank account.</summary>
public sealed record CreateAccountRequest
{
    [Range(1, long.MaxValue)]
    public long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}
