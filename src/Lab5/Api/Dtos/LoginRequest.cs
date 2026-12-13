using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

/// <summary>Credentials for a bank account.</summary>
public sealed record LoginRequest
{
    [Range(1, long.MaxValue)]
    public required long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public required string Password { get; init; }
}
