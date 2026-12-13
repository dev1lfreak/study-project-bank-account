namespace BankAccount.Infrastructure.ConnectDataBase.Entities;

public sealed class TransactionEntity
{
    public long Id { get; set; }

    public long BankAccountId { get; set; }

    public string OperationType { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    public BankAccountEntity BankAccount { get; set; } = null!;
}
