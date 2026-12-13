using System.ComponentModel.DataAnnotations;
using BankAccount.Application.Services;

namespace BankAccount.Api.Dtos;

/// <summary>Amount for a money operation.</summary>
public sealed record MoneyOperationRequest
{
    [CustomValidation(typeof(MoneyOperationRequest), nameof(ValidateAmount))]
    public decimal Amount { get; init; }

    public static ValidationResult? ValidateAmount(decimal amount) =>
        MoneyOperationRules.IsValidAmount(amount)
            ? ValidationResult.Success
            : new ValidationResult(
                "Amount must be between 0.01 and 1000000 with at most two decimal places.",
                [nameof(Amount)]);
}
