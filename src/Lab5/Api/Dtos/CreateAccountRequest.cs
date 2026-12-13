using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

/// <summary>Payload for creating a bank account.</summary>
public sealed record CreateAccountRequest
{
    [Range(1, long.MaxValue)]
    public required long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public required string Password { get; init; }
}
