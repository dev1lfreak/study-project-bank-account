using System.ComponentModel.DataAnnotations;
using Application.Services;

namespace Api.Dtos;

/// <summary>Credentials and amount for a money operation.</summary>
public sealed record MoneyOperationRequest
{
    [Range(1, long.MaxValue)]
    public required long Id { get; init; }

    [Required, MinLength(6), MaxLength(128)]
    public required string Password { get; init; }

    [CustomValidation(typeof(MoneyOperationRequest), nameof(ValidateAmount))]
    public required decimal Amount { get; init; }

    public static ValidationResult? ValidateAmount(decimal amount) =>
        MoneyOperationRules.IsValidAmount(amount)
            ? ValidationResult.Success
            : new ValidationResult(
                "Amount must be between 0.01 and 1000000 with at most two decimal places.",
                [nameof(Amount)]);
}
