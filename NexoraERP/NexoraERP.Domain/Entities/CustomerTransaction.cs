namespace NexoraERP.Domain.Entities;

public class CustomerTransaction
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public string TransactionType { get; set; } = string.Empty;

    public string? ReferenceNumber { get; set; }

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public decimal BalanceAfterTransaction { get; set; }

    public string? Description { get; set; }
}