namespace CoreBanking.Domain;

public class Account
{
    // Construtor privado para o EF Core (ele precisa para mapear o banco)
    private Account() { }

    public Account(Guid id, string accountNumber, string agency, string holderName, string document, decimal initialBalance = 0)
    {
        Id = id;
        AccountNumber = accountNumber;
        Agency = agency;
        HolderName = holderName;
        Document = document;
        Balance = initialBalance;
        AvailableBalance = initialBalance;
        BlockedBalance = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public string Agency { get; private set; } = "0001";
    public string HolderName { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public decimal AvailableBalance { get; private set; }
    public decimal BlockedBalance { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public DateTime CreatedAt { get; private set; }

    // Trava de concorrência otimista nativa do PostgreSQL (xmin)
    public uint Version { get; private set; }

    /// <summary>
    /// Regra de Negócio: Débito em Conta
    /// </summary>
    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("O valor do débito deve ser maior que zero.", nameof(amount));

        if (AvailableBalance < amount)
            throw new InvalidOperationException($"Saldo insuficiente. Disponível: R$ {AvailableBalance:N2}");

        Balance -= amount;
        AvailableBalance -= amount;
    }

    /// <summary>
    /// Regra de Negócio: Crédito em Conta
    /// </summary>
    public void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("O valor do crédito deve ser maior que zero.", nameof(amount));

        Balance += amount;
        AvailableBalance += amount;
    }
}