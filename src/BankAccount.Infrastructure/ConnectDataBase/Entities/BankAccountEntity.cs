namespace BankAccount.Infrastructure.ConnectDataBase.Entities;

public sealed class BankAccountEntity
{
    public long Id { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public ICollection<TransactionEntity> Transactions { get; set; } = [];
}
