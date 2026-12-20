namespace NexoraERP.Domain.Entities;

public class SupplierTransaction
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public string TransactionType { get; set; } = string.Empty;

    public string? ReferenceNumber { get; set; }

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public decimal BalanceAfterTransaction { get; set; }

    public string? Description { get; set; }
}