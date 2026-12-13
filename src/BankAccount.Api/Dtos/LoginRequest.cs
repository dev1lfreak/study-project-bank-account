using System.ComponentModel.DataAnnotations;

namespace BankAccount.Api.Dtos;

/// <summary>Credentials for a bank account.</summary>
public sealed record LoginRequest
{
    [Range(1, long.MaxValue)]
    public long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public string Password { get; init; } = string.Empty;
}
