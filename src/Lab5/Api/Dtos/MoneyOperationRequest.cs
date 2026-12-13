using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

/// <summary>Credentials and amount for a money operation.</summary>
public sealed record MoneyOperationRequest
{
    [Range(1, long.MaxValue)]
    public required long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public required string Password { get; init; }

    [Range(0.01, 1000000)]
    public required decimal Amount { get; init; }
}
