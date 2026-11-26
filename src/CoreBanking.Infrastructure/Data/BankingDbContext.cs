using CoreBanking.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoreBanking.Infrastructure.Data;

public class BankingDbContext : DbContext
{
    public BankingDbContext(DbContextOptions<BankingDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Mapeamento da tabela 'accounts'
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("accounts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccountNumber).HasColumnName("account_number").HasMaxLength(20);
            entity.Property(e => e.Agency).HasColumnName("agency").HasMaxLength(10);
            entity.Property(e => e.HolderName).HasColumnName("holder_name").HasMaxLength(150);
            entity.Property(e => e.Document).HasColumnName("document").HasMaxLength(20);
            entity.Property(e => e.Balance).HasColumnName("balance").HasPrecision(18, 2);
            entity.Property(e => e.AvailableBalance).HasColumnName("available_balance").HasPrecision(18, 2);
            entity.Property(e => e.BlockedBalance).HasColumnName("blocked_balance").HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");

            // 🔒 CONCORRÊNCIA OTIMISTA: Mapeia a coluna nativa xmin do PostgreSQL
            entity.Property(e => e.Version).IsRowVersion();
        });

        // 2. Mapeamento da tabela 'transactions'
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("transactions");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(100);
            entity.Property(e => e.CorrelationId).HasColumnName("correlation_id").HasMaxLength(100);
            entity.Property(e => e.FromAccountId).HasColumnName("from_account_id");
            entity.Property(e => e.ToAccountId).HasColumnName("to_account_id");
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status").HasConversion<string>();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.SettledAt).HasColumnName("settled_at");

            // 🔒 Índice Único de Idempotência
            entity.HasIndex(e => e.IdempotencyKey).IsUnique();
        });

        // 3. Mapeamento da tabela 'ledger_entries'
        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.ToTable("ledger_entries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TransactionId).HasColumnName("transaction_id");
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.Type).HasColumnName("type").HasConversion<string>();
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
            entity.Property(e => e.BalanceAfter).HasColumnName("balance_after").HasPrecision(18, 2);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });
    }
}