namespace CoreBanking.Domain;

public enum TransactionStatus
{
    Pending,
    Settled,
    Rejected
}

public class Transaction
{
    private Transaction() { }

    public Transaction(
        Guid id,
        string idempotencyKey,
        string correlationId,
        Guid fromAccountId,
        Guid toAccountId,
        decimal amount,
        string? description = null)
    {
        if (amount <= 0)
            throw new ArgumentException("O valor da transação deve ser positivo.", nameof(amount));

        if (fromAccountId == toAccountId)
            throw new ArgumentException("A conta de origem e destino não podem ser a mesma.");

        Id = id;
        IdempotencyKey = idempotencyKey;
        CorrelationId = correlationId;
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        Amount = amount;
        Description = description ?? "Transferência Pix";
        Status = TransactionStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string CorrelationId { get; private set; } = string.Empty;
    public Guid FromAccountId { get; private set; }
    public Guid ToAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public TransactionStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SettledAt { get; private set; }

    /// <summary>
    /// Marca a transação como liquidada com sucesso no Ledger
    /// </summary>
    public void Settle()
    {
        Status = TransactionStatus.Settled;
        SettledAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca a transação como rejeitada (ex: saldo insuficiente)
    /// </summary>
    public void Reject()
    {
        Status = TransactionStatus.Rejected;
    }
}