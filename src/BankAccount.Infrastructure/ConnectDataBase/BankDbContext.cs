using BankAccount.Infrastructure.ConnectDataBase.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankAccount.Infrastructure.ConnectDataBase;

public sealed class BankDbContext : DbContext
{
    public BankDbContext(DbContextOptions<BankDbContext> options)
        : base(options)
    {
    }

    public DbSet<BankAccountEntity> BankAccounts => Set<BankAccountEntity>();

    public DbSet<TransactionEntity> Transactions => Set<TransactionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BankAccountEntity>(entity =>
        {
            entity.ToTable("bank_accounts");
            entity.HasKey(account => account.Id);
            entity.Property(account => account.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(account => account.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(512)
                .IsRequired();
            entity.Property(account => account.Balance)
                .HasColumnName("balance")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        modelBuilder.Entity<TransactionEntity>(entity =>
        {
            entity.ToTable("transactions");
            entity.HasKey(transaction => transaction.Id);
            entity.Property(transaction => transaction.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(transaction => transaction.BankAccountId).HasColumnName("bank_account_id");
            entity.Property(transaction => transaction.OperationType)
                .HasColumnName("operation_type")
                .HasMaxLength(32)
                .IsRequired();
            entity.Property(transaction => transaction.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2)
                .IsRequired();
            entity.Property(transaction => transaction.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.HasOne(transaction => transaction.BankAccount)
                .WithMany(account => account.Transactions)
                .HasForeignKey(transaction => transaction.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
