using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BankAccount.Api.Services;

public sealed class RequestValidationException(IEnumerable<ValidationResult> results)
    : ValidationException("Invalid request.")
{
    public IDictionary<string, string[]> Errors { get; } = results
        .SelectMany(result => result.MemberNames.DefaultIfEmpty(string.Empty)
            .Select(name => new
            {
                Field = JsonNamingPolicy.CamelCase.ConvertName(name),
                Message = result.ErrorMessage ?? "Invalid value.",
            }))
        .GroupBy(error => error.Field)
        .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());
}
