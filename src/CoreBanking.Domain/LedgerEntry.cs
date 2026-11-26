namespace CoreBanking.Domain;

public enum LedgerEntryType
{
    Debit,
    Credit
}

public class LedgerEntry
{
    private LedgerEntry() { }

    public LedgerEntry(
        Guid id,
        Guid transactionId,
        Guid accountId,
        LedgerEntryType type,
        decimal amount,
        decimal balanceAfter,
        string? description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("O valor do lançamento contábil deve ser positivo.", nameof(amount));

        Id = id;
        TransactionId = transactionId;
        AccountId = accountId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        Description = description ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public Guid AccountId { get; private set; }
    public LedgerEntryType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
}