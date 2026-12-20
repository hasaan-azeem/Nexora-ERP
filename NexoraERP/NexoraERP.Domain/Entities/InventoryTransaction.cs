namespace NexoraERP.Domain.Entities;

public class InventoryTransaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public string TransactionType { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal StockBefore { get; set; }

    public decimal StockAfter { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }
}